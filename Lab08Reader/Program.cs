using System.Xml.Serialization;
using Lab08.animals;

class Program
{
    static void Main()
    {
        Console.Write("xml path: ");
        string path = Console.ReadLine() ?? "";

        try
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Animal));
            using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            Animal animal = (Animal)(serializer.Deserialize(stream) ?? throw new Exception("animal not found"));

            Console.WriteLine($"\ntype: {animal.GetType().Name}");
            Console.WriteLine($"animal: {animal}");
            Console.WriteLine($"food: {animal.GetFavouriteFood()}");
            animal.SayHello();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}

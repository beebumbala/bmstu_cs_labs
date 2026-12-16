using System.Xml.Serialization;
using Lab08.animals;
using Lab08.files;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("-------TASK 1-------");
            TestSerialization();

            Console.WriteLine("\n-------TASK 2-------");
            TestFiles();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void TestSerialization()
    {
        Animal animal = new Cow("cow", "RU", true);
        Console.WriteLine($"animal: {animal}");

        string path = Path.Combine(AppContext.BaseDirectory, "animal.xml");
        XmlSerializer serializer = new XmlSerializer(typeof(Animal));
        using (FileStream stream = new FileStream(path, FileMode.Create))
            serializer.Serialize(stream, animal);

        Console.WriteLine($"xml saved: {path}");
    }

    static void TestFiles()
    {
        Console.Write("directory: ");
        string path = Console.ReadLine() ?? "";
        Console.Write("file name: ");
        string name = Console.ReadLine() ?? "";

        FileFinder finder = new FileFinder();
        int count = 0;
        foreach (string file in finder.Find(path, name))
        {
            count++;
            Console.WriteLine($"\nfound: {file}");
            finder.Show(file);

            Console.Write("compress (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
                Console.WriteLine($"archive saved: {finder.Compress(file)}");
        }

        if (count == 0)
            Console.WriteLine("file not found");
    }
}

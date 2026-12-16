using Animals.animals;
using Lab07.reflection;

class Program
{
    static void Main()
    {
        Console.WriteLine("-------TASK 1-------");
        Animal[] animals =
        {
            new Cow("cow", "RU"),
            new Lion("simba", "ZA"),
            new Pig("jorah", "RU", true)
        };

        foreach (Animal animal in animals)
        {
            Console.WriteLine($"{animal.Name}; {animal.Country}; {animal.WhatAnimal}");
            Console.WriteLine($"classification: {animal.GetClassificationAnimal()}");
            Console.WriteLine($"food: {animal.GetFavouriteFood()}");
            animal.SayHello();
        }

        Console.WriteLine("\ndeconstruct:");
        (string country, bool hide, string name, string whatAnimal) = animals[0];
        Console.WriteLine($"{country}; {hide}; {name}; {whatAnimal}");

        DiagramWriter writer = new DiagramWriter();
        string path = Path.Combine(AppContext.BaseDirectory, "diagram.xml");
        writer.Save(typeof(Animal).Assembly, path);
        Console.WriteLine($"\nxml saved: {path}");
    }
}

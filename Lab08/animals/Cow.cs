namespace Lab08.animals;

public class Cow : Animal
{
    public Cow() : this("", "") { }

    public Cow(string name, string country, bool hideFromOtherAnimals = false)
        : base(country, hideFromOtherAnimals, name, "cow", eClassificationAnimal.Herbivores) { }

    public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Plants;

    public override void SayHello() => Console.WriteLine("cow: moo");
}

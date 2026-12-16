namespace Lab08.animals;

public class Pig : Animal
{
    public Pig() : this("", "") { }

    public Pig(string name, string country, bool hideFromOtherAnimals = false)
        : base(country, hideFromOtherAnimals, name, "pig", eClassificationAnimal.Omnivores) { }

    public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Everything;

    public override void SayHello() => Console.WriteLine("pig: oink");
}

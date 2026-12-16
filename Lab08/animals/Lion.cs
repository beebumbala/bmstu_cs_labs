namespace Lab08.animals;

public class Lion : Animal
{
    public Lion() : this("", "") { }

    public Lion(string name, string country, bool hideFromOtherAnimals = false)
        : base(country, hideFromOtherAnimals, name, "lion", eClassificationAnimal.Carnivores) { }

    public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Meat;

    public override void SayHello() => Console.WriteLine("lion: roar");
}

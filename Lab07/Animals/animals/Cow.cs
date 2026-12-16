using Animals.attributes;

namespace Animals.animals;

[Comment("cow eats plants")]
public class Cow : Animal
{
    public Cow(string name, string country, bool hideFromOtherAnimals = false)
        : base(country, hideFromOtherAnimals, name, "cow", eClassificationAnimal.Herbivores) { }

    public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Plants;

    public override void SayHello() => Console.WriteLine("cow: moo");
}

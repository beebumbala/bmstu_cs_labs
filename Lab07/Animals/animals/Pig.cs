using Animals.attributes;

namespace Animals.animals;

[Comment("pig eats everything")]
public class Pig : Animal
{
    public Pig(string name, string country, bool hideFromOtherAnimals = false)
        : base(country, hideFromOtherAnimals, name, "pig", eClassificationAnimal.Omnivores) { }

    public override eFavoriteFood GetFavouriteFood() => eFavoriteFood.Everything;

    public override void SayHello() => Console.WriteLine("pig: what pig says??");
}

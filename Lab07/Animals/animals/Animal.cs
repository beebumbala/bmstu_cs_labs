using Animals.attributes;

namespace Animals.animals;

[Comment("base animal class")]
public abstract class Animal
{
    public string Country { get; set; }
    public bool HideFromOtherAnimals { get; set; }
    public string Name { get; set; }
    public string WhatAnimal { get; }
    public eClassificationAnimal Classification { get; }

    protected Animal(string country, bool hideFromOtherAnimals, string name,
        string whatAnimal, eClassificationAnimal classification)
    {
        Country = country;
        HideFromOtherAnimals = hideFromOtherAnimals;
        Name = name;
        WhatAnimal = whatAnimal;
        Classification = classification;
    }

    public void Deconstruct(out string country, out bool hideFromOtherAnimals,
        out string name, out string whatAnimal)
    {
        country = Country;
        hideFromOtherAnimals = HideFromOtherAnimals;
        name = Name;
        whatAnimal = WhatAnimal;
    }

    public eClassificationAnimal GetClassificationAnimal() => Classification;

    public abstract eFavoriteFood GetFavouriteFood();

    public abstract void SayHello();
}

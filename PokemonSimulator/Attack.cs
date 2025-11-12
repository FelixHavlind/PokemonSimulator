namespace PokemonSimulator;

public class Attack(string name, ElementType type, int basePower)
{
    public string Name { get; init; } = name;
    public ElementType Type { get; init; } = type;
    public int BasePower { get; set; } = basePower;
    
    public void Use(int level)
    {
        Console.WriteLine($"{Name} hit with a total power of {BasePower + level}.");
    }
}
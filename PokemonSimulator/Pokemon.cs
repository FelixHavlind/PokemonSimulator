namespace PokemonSimulator;

public abstract class Pokemon
{
    public string Name { get; set; }
    public int Level { get; set; }
    public ElementType Type { get; init; }
    public List<Attack> Attacks { get; }
    
    public Pokemon(string name, int level, ElementType type, List<Attack> attacks)
    {
        if (name.Length is < 2 or > 15)
            throw new ArgumentException("Name must be between 2 and 15 characters.");
        
        if (level is < 1 or > 100)
            throw new ArgumentException("Level must be between 1 and 100.");
        
        Name = name;
        Level = level;
        Type = type;
        Attacks = attacks;
    }

    public void RandomAttack()
    {
        Attacks.ElementAt(Random.Shared.Next(0, Attacks.Count)).Use(Level);
    }
    public void Attack()
    {
        for (var option = 0; option < Attacks.Count; option++)
        {
            Console.WriteLine($"({option + 1}) {Attacks.ElementAt(option).Name}");
        }
        
        Console.WriteLine($"What will {Name} do?");
        
        var input = Console.ReadLine();

        if (!int.TryParse(input, out var result))
        {
            throw new ArgumentException("Input must be an integer.");
        }
        
        Attacks.ElementAt(result - 1).Use(Level);
    }
    public virtual Pokemon? RaiseLevel()
    {
        Console.WriteLine($"{Name} grew to Lv. {++Level}!");
        return null;
    }
    public virtual void Speak()
    {
        Console.WriteLine($"{Name}: *Generic Sounds*");
    }
}
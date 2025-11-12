using PokemonSimulator;

public class Chimchar(int level, List<Attack> attacks) : FirePokemon("Chimchar", level, attacks), IEvolvable
{
    public void Evolve()
    {
        Console.WriteLine("What?");
        Console.WriteLine($"{Name} is evolving!");
        Console.ReadLine();

        var name = Name;
        Name = "Monferno";
        Level += 10;
        
        Console.WriteLine($"Congratulations! Your {name} evolved into {Name}!");
    }
}
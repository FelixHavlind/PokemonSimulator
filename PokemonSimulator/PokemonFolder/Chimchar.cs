namespace PokemonSimulator.PokemonFolder;

public class Chimchar(int level, List<Attack> attacks) : FirePokemon("Chimchar", level, attacks), IEvolvable
{
    private const int EvolveLevel = 6;

    public Pokemon Evolve()
    {
        Console.WriteLine("What?");
        Console.WriteLine($"{Name} is evolving!");
        Console.ReadLine();
        Console.WriteLine($"Congratulations! Your {Name} evolved into Monferno!");

        return new Monferno(this);
    }

    public override Pokemon? RaiseLevel()
    {
        base.RaiseLevel();

        return Level >= EvolveLevel ? Evolve() : null;
    }

    public override void Speak()
    {
        Console.WriteLine($"{Name}: Chimichanga!");
    }
}
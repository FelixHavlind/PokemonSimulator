namespace PokemonSimulator.PokemonFolder;

public class Monferno(Chimchar chimchar) : FirePokemon("Monferno", chimchar.Level + 10, chimchar.Attacks), IEvolvable
{
    private const int EvolveLevel = 17;
    
    public Pokemon Evolve()
    {
        Console.WriteLine("What?");
        Console.WriteLine($"{Name} is evolving!");
        Console.ReadLine();
        Console.WriteLine($"Congratulations! Your {Name} evolved into Infernape!");

        return new Infernape(this);
    }
    
    public override Pokemon? RaiseLevel()
    {
        base.RaiseLevel();

        return Level >= EvolveLevel ? Evolve() : null;
    }
    
    public override void Speak()
    {
        Console.WriteLine($"{Name}: Speaking Monferno!");
    }
}
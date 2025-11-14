namespace PokemonSimulator.PokemonFolder;

public sealed class Infernape(Monferno monferno) : FirePokemon("Infernape", monferno.Level + 10, monferno.Attacks)
{
    public override void Speak()
    {
        Console.WriteLine($"{Name}: RAWR!");
    }
}
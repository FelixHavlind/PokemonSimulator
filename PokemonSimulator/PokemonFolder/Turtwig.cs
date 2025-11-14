namespace PokemonSimulator.PokemonFolder;

public class Turtwig(int level, List<Attack> attacks) : GrassPokemon("Turtwig", level, attacks)
{
    public override void Speak()
    {
        Console.WriteLine($"{Name}: Squirtle!");
    }
}
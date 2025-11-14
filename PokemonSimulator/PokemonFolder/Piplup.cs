namespace PokemonSimulator.PokemonFolder;

public class Piplup(int level, List<Attack> attacks) : WaterPokemon("Piplup", level, attacks)
{
    public override void Speak()
    {
        Console.WriteLine($"{Name}: Pip!");
    }
}
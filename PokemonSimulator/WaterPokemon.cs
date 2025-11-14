namespace PokemonSimulator;

public abstract class WaterPokemon(string name, int level, List<Attack> attacks)
    : Pokemon(name, level, ElementType.Water, attacks)
{
    
}
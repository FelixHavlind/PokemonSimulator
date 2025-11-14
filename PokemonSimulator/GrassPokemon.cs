namespace PokemonSimulator;

public abstract class GrassPokemon(string name, int level, List<Attack> attacks)
    : Pokemon(name, level, ElementType.Grass, attacks)
{
    
}
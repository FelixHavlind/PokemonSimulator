using PokemonSimulator.PokemonFolder;

namespace PokemonSimulator;

internal static class Program
{
    private static readonly Attack Absorb = new Attack("Absorb", ElementType.Grass, 20);
    private static readonly Attack RazorLeaf = new Attack("Razor Leaf", ElementType.Grass, 55);
    private static readonly Attack Ember = new Attack("Ember", ElementType.Fire, 40);
    private static readonly Attack FireSpin = new Attack("Fire Spin", ElementType.Fire, 15);
    private static readonly Attack Bubble = new Attack("Bubble", ElementType.Water, 20);
    private static readonly Attack AquaJet = new Attack("Aqua Jet", ElementType.Water, 40);

    private static readonly LegendaryAttack AbsorbLegendary = new LegendaryAttack(Absorb);
    private static readonly LegendaryAttack EmberLegendary = new LegendaryAttack(Ember);
    private static readonly LegendaryAttack BubbleLegendary = new LegendaryAttack(Bubble);
    
    private static void Main()
    {
        List<Pokemon> pokemons = [
            new Chimchar(5, [Ember, EmberLegendary]),
            new Piplup(5, [Bubble]),
            new Turtwig(5, [Absorb])
        ];

        foreach (var pokemon in pokemons.ToList())
        {
            pokemon.Speak();
            pokemon.Attack();
            var evolved = pokemon.RaiseLevel();

            if (evolved == null) continue;
            pokemons.Add(evolved);
            pokemons.Remove(pokemon);
        }

        foreach (var pokemon in pokemons.ToList())
        {
            pokemon.Speak();
            pokemon.Attack();
            var evolved = pokemon.RaiseLevel();

            if (evolved == null) continue;
            pokemons.Add(evolved);
            pokemons.Remove(pokemon);
        }

        foreach (var pokemon in pokemons.ToList())
        {
            pokemon.Speak();
            pokemon.Attack();
            var evolved = pokemon.RaiseLevel();

            if (evolved == null) continue;
            pokemons.Add(evolved);
            pokemons.Remove(pokemon);
        }
    }
}
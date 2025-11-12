namespace PokemonSimulator;

internal static class Program
{
    static Attack _razorLeaf = new Attack("Razor Leaf", ElementType.Grass, 55);
    static Attack _absorb = new Attack("Absorb", ElementType.Grass, 20);
    static Attack _ember = new Attack("Ember", ElementType.Fire, 40);
    static Attack _fireSpin = new Attack("Fire Spin", ElementType.Fire, 15);
    static Attack _bubble = new Attack("Bubble", ElementType.Water, 20);
    static Attack _aquaJet = new Attack("Aqua Jet", ElementType.Water, 40);
    
    private static void Main()
    {
        List<Pokemon> pokemons = [
            new Chimchar(5, [_ember]),
            new Piplup(5, [_bubble]),
            new Turtwig(5, [_razorLeaf])];

        foreach (var pokemon in pokemons)
        {
            pokemon.RaiseLevel();
            pokemon.Attack();

            if (pokemon is IEvolvable evolvable)
            {
                evolvable.Evolve();
            }
        }
    }
}
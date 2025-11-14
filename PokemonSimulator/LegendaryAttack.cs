namespace PokemonSimulator;

public class LegendaryAttack(Attack baseAttack) : Attack("Legendary " + baseAttack.Name, baseAttack.Type, baseAttack.BasePower)
{
    public override void Use(int level)
    {
        Console.WriteLine($"{Name} unleashes it's potential with a power of {BasePower + level * 2}.");
    }
}

using _2026_04_11_enemy_factory_exercise;

internal class Program
{
    static void Main()
    {
        Enemy enemy = EnemyFactory.Instance.CreateEnemy(EnemyType.Goblin);

        Console.WriteLine("Enemy spawned!");
        Console.WriteLine($"Type: {enemy.Name}");
        Console.WriteLine($"Health: {enemy.Health}");
        Console.WriteLine($"Damage: {enemy.Damage}");
    }
}
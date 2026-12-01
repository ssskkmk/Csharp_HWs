using System.Text;

namespace Task6;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Monster monster = new Monster("Гоблин", 30);
        monster.Died += LogDeath;
        monster.Died += GiveExperience;

        monster.TakeDamage(15);
        monster.TakeDamage(20);
    }

    private static void LogDeath(string name)
    {
        Console.WriteLine($"[Лог] Монстр {name} убит");
    }

    private static void GiveExperience(string name)
    {
        Console.WriteLine($"[Опыт] +50 за {name}");
    }
}

using System.Text;

namespace Task4;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        GameTimer timer = new GameTimer(3);
        timer.TimeUp += ShowTimeUp;

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }

    private static void ShowTimeUp()
    {
        Console.WriteLine("Время вышло!");
    }
}

using System.Text;

namespace Task7;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        List<int> even = NumberFilter.Filter(numbers, number => number % 2 == 0);
        Console.WriteLine($"Чётные числа: {string.Join(", ", even)}");

        List<int> greaterThanFive = NumberFilter.Filter(numbers, number => number > 5);
        Console.WriteLine($"Числа больше 5: {string.Join(", ", greaterThanFive)}");
    }
}

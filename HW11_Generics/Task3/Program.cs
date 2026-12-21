using System.Text;

namespace Task3;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        MyList<int> numbers = new MyList<int>();
        for (int i = 1; i <= 6; i++)
        {
            numbers.Add(i * 10);
        }

        Print(numbers);
        Console.WriteLine($"Размер: {numbers.Size}, вместимость: {numbers.Capacity}");

        numbers.Erase(2);
        numbers[0] = 100;
        Print(numbers);

        numbers.Capacity = numbers.Size;
        Console.WriteLine($"После уменьшения буфера: {numbers.Capacity}");
        numbers.Add(70);
        Print(numbers);
        Console.WriteLine($"Размер: {numbers.Size}, вместимость: {numbers.Capacity}");

        MyList<string> items = new MyList<string>(0);
        items.Add("Меч");
        items.Add("Щит");
        items.Erase(0);
        Print(items);
    }

    private static void Print<T>(MyList<T> list)
    {
        for (int i = 0; i < list.Size; i++)
        {
            if (i > 0)
            {
                Console.Write(", ");
            }

            Console.Write(list[i]);
        }

        Console.WriteLine();
    }
}

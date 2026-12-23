namespace CSharpPracticum.Common;

public static class ConsoleHelper
{
    public static void PrintTaskHeader(ITask task)
    {
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"Задание: {task.Title}");
        Console.WriteLine(new string('-', 50));
        Console.WriteLine("Описание:");
        Console.WriteLine("  " + task.Description);
        Console.WriteLine();
        Console.WriteLine("Требования:");
        foreach (string requirement in task.Requirements)
        {
            Console.WriteLine("  - " + requirement);
        }
        Console.WriteLine(new string('-', 50));
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter для возврата в меню...");
        Console.ReadLine();
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;
            if (int.TryParse(input, out int value)) return value;
            Console.WriteLine("Ошибка: введите целое число.");
        }
    }

    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;
            if (double.TryParse(input, out double value)) return value;
            Console.WriteLine("Ошибка: введите число.");
        }
    }

    public static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) return input;
            Console.WriteLine("Ошибка: строка не должна быть пустой.");
        }
    }
}
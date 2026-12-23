using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task07_ReverseString : TaskBase
{
    public Task07_ReverseString() : base(
        "7. Реверс строки без LINQ",
        "Перевернуть введённую строку.",
        "Не использовать Array.Reverse и LINQ",
        "Реализовать через цикл for или swap",
        "Пустая строка и строка из одного символа обрабатываются корректно")
    {
    }

    public override void Run()
    {
        Console.Write("Введите строку: ");
        string input = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Исходная: \"{input}\"");
        Console.WriteLine($"Реверс:   \"{ReverseStringNoLinq(input)}\"");
    }

    private static string ReverseStringNoLinq(string s)
    {
        if (string.IsNullOrEmpty(s) || s.Length == 1)
        {
            return s ?? string.Empty;
        }

        char[] chars = s.ToCharArray();
        for (int i = 0; i < chars.Length / 2; i++)
        {
            char temp = chars[i];
            chars[i] = chars[chars.Length - 1 - i];
            chars[chars.Length - 1 - i] = temp;
        }
        return new string(chars);
    }
}

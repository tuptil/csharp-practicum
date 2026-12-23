using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task12_Palindrome : TaskBase
{
    public Task12_Palindrome() : base(
        "12. Палиндром",
        "Проверить, является ли строка палиндромом.",
        "Игнорировать регистр",
        "Игнорировать пробелы и знаки пунктуации",
        "Не использовать LINQ Reverse",
        "Пустая строка и строка из одного символа — палиндром")
    {
    }

    public override void Run()
    {
        Console.Write("Введите строку: ");
        string input = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Результат: {IsPalindrome(input)}");
    }

    private static bool IsPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s)) return true;

        char[] filtered = new char[s.Length];
        int len = 0;
        foreach (char c in s)
        {
            if (char.IsLetterOrDigit(c))
            {
                filtered[len++] = char.ToLower(c);
            }
        }

        for (int i = 0; i < len / 2; i++)
        {
            if (filtered[i] != filtered[len - 1 - i])
            {
                return false;
            }
        }
        return true;
    }
}

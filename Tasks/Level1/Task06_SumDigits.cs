using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task06_SumDigits : TaskBase
{
    public Task06_SumDigits() : base(
        "6. Сумма цифр числа (строка + арифметика)",
        "Найти сумму цифр введённого числа.",
        "Способ 1: число → ToString() → обход символов",
        "Способ 2: while с % 10 и / 10",
        "Отрицательные числа — брать модуль")
    {
    }

    public override void Run()
    {
        int number = ConsoleHelper.ReadInt("Введите целое число: ");
        Console.WriteLine($"Способ 1 (строка):     {SumDigitsString(number)}");
        Console.WriteLine($"Способ 2 (арифметика): {SumDigitsArithmetic(number)}");
    }

    private static int SumDigitsString(int number)
    {
        long n = Math.Abs((long)number);
        string s = n.ToString();
        int sum = 0;
        foreach (char c in s)
        {
            sum += c - '0';
        }
        return sum;
    }

    private static int SumDigitsArithmetic(int number)
    {
        long n = Math.Abs((long)number);
        int sum = 0;
        while (n > 0)
        {
            sum += (int)(n % 10);
            n /= 10;
        }
        return sum;
    }
}

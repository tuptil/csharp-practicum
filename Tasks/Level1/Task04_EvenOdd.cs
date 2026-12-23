using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task04_EvenOdd : TaskBase
{
    public Task04_EvenOdd() : base(
        "4. Чётность числа (два способа)",
        "Определить, чётное ли введённое число.",
        "Способ 1: через % 2 == 0",
        "Способ 2: через тернарный оператор ? :",
        "Оба способа реализовать отдельными методами")
    {
    }

    public override void Run()
    {
        int number = ConsoleHelper.ReadInt("Введите целое число: ");
        Console.WriteLine($"Способ 1 (% 2 == 0): {CheckModulo(number)}");
        Console.WriteLine($"Способ 2 (тернарный): {CheckTernary(number)}");
    }

    private static string CheckModulo(int number)
    {
        if (number % 2 == 0)
        {
            return "Чётное";
        }
        return "Нечётное";
    }

    private static string CheckTernary(int number)
    {
        return number % 2 == 0 ? "Чётное" : "Нечётное";
    }
}

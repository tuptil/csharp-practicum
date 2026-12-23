using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task18_TryParseVsTryCatch : TaskBase
{
    public Task18_TryParseVsTryCatch() : base(
        "18. TryParse vs try/catch",
        "Сравнить два способа обработки некорректного ввода числа.",
        "Способ 1: int.TryParse",
        "Способ 2: int.Parse в try/catch",
        "Оба оформить отдельными методами",
        "Продемонстрировать на «abc» и «123»")
    {
    }

    public override void Run()
    {
        string[] inputs = { "123", "abc" };
        foreach (string input in inputs)
        {
            bool ok1 = ParseWithTryParse(input, out int v1);
            bool ok2 = ParseWithTryCatch(input, out int v2);
            Console.WriteLine($"Ввод \"{input}\": TryParse={ok1}, значение={v1}; try/catch={ok2}, значение={v2}");
        }
    }

    private static bool ParseWithTryParse(string input, out int value)
    {
        return int.TryParse(input, out value);
    }

    private static bool ParseWithTryCatch(string input, out int value)
    {
        try
        {
            value = int.Parse(input);
            return true;
        }
        catch (FormatException)
        {
            value = 0;
            return false;
        }
    }
}

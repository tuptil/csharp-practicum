using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task23_Nullable : TaskBase
{
    public Task23_Nullable() : base(
        "23. Nullable-типы, ??, ?.",
        "Продемонстрировать работу с nullable.",
        "Метод int? FindValue(string key) возвращает null, если ключа нет",
        "Использовать ?? для значения по умолчанию",
        "Использовать ?. для безопасного доступа",
        "Использовать HasValue / Value с проверкой")
    {
    }

    public override void Run()
    {
        int? found = FindValue("one");
        int foundValue = found.HasValue ? found.Value : -1;
        int foundDefault = found ?? -1;
        Console.WriteLine($"Найден one: HasValue={found.HasValue}, Value={foundValue}, ??={foundDefault}");

        int? missing = FindValue("three");
        int missingDefault = missing ?? -1;
        Console.WriteLine($"Ключ three: HasValue={missing.HasValue}, ??={missingDefault}");
        if (missing.HasValue)
        {
            Console.WriteLine($"Value={missing.Value}");
        }
        else
        {
            Console.WriteLine("Value отсутствует (null)");
        }

        NullableBox nullBox = null;
        NullableBox box = new NullableBox { Text = "Привет" };
        string nullText = nullBox?.Text ?? "null";
        string boxText = box?.Text ?? "null";
        int nullLength = nullBox?.Text?.Length ?? 0;
        Console.WriteLine($"nullBox?.Text ?? default = {nullText}");
        Console.WriteLine($"box?.Text ?? default = {boxText}");
        Console.WriteLine($"nullBox?.Text?.Length ?? 0 = {nullLength}");
    }

    private static int? FindValue(string key)
    {
        Dictionary<string, int> dict = new Dictionary<string, int>
        {
            { "one", 1 },
            { "two", 2 }
        };

        if (dict.TryGetValue(key, out int value))
        {
            return value;
        }
        return null;
    }

    private sealed class NullableBox
    {
        public string Text { get; set; } = string.Empty;
    }
}

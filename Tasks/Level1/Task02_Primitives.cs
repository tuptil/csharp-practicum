using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task02_Primitives : TaskBase
{
    public Task02_Primitives() : base(
        "2. Переменные примитивных типов",
        "Объявить переменные примитивных типов и вывести значения и типы.",
        "Использовать int, long, double, float, decimal, bool, char, string",
        "Вывести значение и GetType().Name",
        "decimal с суффиксом m, float с суффиксом f")
    {
    }

    public override void Run()
    {
        int intVar = 42;
        long longVar = 1234567890123L;
        double doubleVar = 3.14159;
        float floatVar = 2.5f;
        decimal decimalVar = 100.50m;
        bool boolVar = true;
        char charVar = 'A';
        string stringVar = "Привет";

        Console.WriteLine($"intVar = {intVar} ({intVar.GetType().Name})");
        Console.WriteLine($"longVar = {longVar} ({longVar.GetType().Name})");
        Console.WriteLine($"doubleVar = {doubleVar} ({doubleVar.GetType().Name})");
        Console.WriteLine($"floatVar = {floatVar} ({floatVar.GetType().Name})");
        Console.WriteLine($"decimalVar = {decimalVar} ({decimalVar.GetType().Name})");
        Console.WriteLine($"boolVar = {boolVar} ({boolVar.GetType().Name})");
        Console.WriteLine($"charVar = {charVar} ({charVar.GetType().Name})");
        Console.WriteLine($"stringVar = {stringVar} ({stringVar.GetType().Name})");
    }
}

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task20_Generics : TaskBase
{
    public Task20_Generics() : base(
        "20. Обобщения: Swap<T>, Max<T> с IComparable<T>",
        "Написать обобщённые методы Swap и Max.",
        "Swap<T>(ref T a, ref T b) меняет значения местами",
        "Max<T>(T a, T b) where T : IComparable<T> возвращает большее",
        "Продемонстрировать на int, string, double")
    {
    }

    public override void Run()
    {
        int a = 5, b = 10;
        Swap(ref a, ref b);
        Console.WriteLine($"Swap int: a={a}, b={b}");

        string s1 = "яблоко", s2 = "банан";
        Swap(ref s1, ref s2);
        Console.WriteLine($"Swap string: s1={s1}, s2={s2}");

        double d1 = 1.5, d2 = 2.5;
        Swap(ref d1, ref d2);
        Console.WriteLine($"Swap double: d1={d1}, d2={d2}");

        Console.WriteLine($"Max int: {Max(5, 10)}");
        Console.WriteLine($"Max string: {Max("яблоко", "банан")}");
        Console.WriteLine($"Max double: {Max(1.5, 2.5)}");
    }

    private static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    private static T Max<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) >= 0 ? a : b;
    }
}

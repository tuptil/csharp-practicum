using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task37_FibonacciMemo : TaskBase
{
    public Task37_FibonacciMemo() : base(
        "37. Мемоизация Фибоначчи через Dictionary",
        "Реализовать мемоизированную функцию Фибоначчи.",
        "Обычная рекурсивная версия для сравнения",
        "Мемоизированная версия с Dictionary<int, long>",
        "Замерить время на N = 30–35 через Stopwatch",
        "Вывести оба времени и разницу")
    {
    }

    public override void Run()
    {
        const int n = 35;
        Stopwatch sw = new Stopwatch();

        sw.Start();
        long recursive = FibRecursive(n);
        sw.Stop();
        long recTime = sw.ElapsedMilliseconds;

        sw.Restart();
        Dictionary<int, long> memo = new Dictionary<int, long>();
        long memoized = FibMemo(n, memo);
        sw.Stop();
        long memoTime = sw.ElapsedMilliseconds;

        Console.WriteLine($"N = {n}");
        Console.WriteLine($"Рекурсия:      {recursive}, {recTime} мс");
        Console.WriteLine($"Мемоизация:    {memoized}, {memoTime} мс");
        Console.WriteLine($"Разница:       {Math.Abs(recTime - memoTime)} мс");
    }

    private static long FibRecursive(int n)
    {
        if (n <= 1) return n;
        return FibRecursive(n - 1) + FibRecursive(n - 2);
    }

    private static long FibMemo(int n, Dictionary<int, long> memo)
    {
        if (n <= 1) return n;
        if (memo.TryGetValue(n, out long value)) return value;
        long result = FibMemo(n - 1, memo) + FibMemo(n - 2, memo);
        memo[n] = result;
        return result;
    }
}

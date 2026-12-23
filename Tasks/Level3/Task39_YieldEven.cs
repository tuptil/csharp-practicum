using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task39_YieldEven : TaskBase
{
    public Task39_YieldEven() : base(
        "39. yield return — генератор чётных чисел",
        "Реализовать генератор чётных чисел через yield return.",
        "IEnumerable<int> GetEvenNumbers(int max)",
        "Именно yield return, без промежуточного списка",
        "Продемонстрировать работу в foreach",
        "Показать ленивость — сообщение внутри генератора печатается по одному")
    {
    }

    public override void Run()
    {
        foreach (int number in GetEvenNumbers(10))
        {
            Console.WriteLine($"Получено: {number}");
        }
    }

    private static IEnumerable<int> GetEvenNumbers(int max)
    {
        for (int i = 0; i <= max; i += 2)
        {
            Console.WriteLine($"Генератор вернул {i}");
            yield return i;
        }
    }
}

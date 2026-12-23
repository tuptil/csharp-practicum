using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task22_Params : TaskBase
{
    public Task22_Params() : base(
        "22. params-метод + перегрузка",
        "Написать метод суммы с params и его перегрузку.",
        "Sum(params int[] numbers) — сумма произвольного числа чисел",
        "Перегрузка Sum(IEnumerable<int>) — та же логика для коллекции",
        "Продемонстрировать Sum(1,2,3), Sum(new[]{1,2,3}), Sum()",
        "Пустой вызов возвращает 0")
    {
    }

    public override void Run()
    {
        int sum1 = Sum(1, 2, 3);
        int sum2 = Sum(new[] { 1, 2, 3 });
        int sum3 = Sum();
        int sum4 = Sum(new List<int> { 1, 2, 3 });

        Console.WriteLine($"Sum(1, 2, 3) = {sum1}");
        Console.WriteLine($"Sum(array) = {sum2}");
        Console.WriteLine($"Sum() = {sum3}");
        Console.WriteLine($"Sum(List) = {sum4}");
    }

    private static int Sum(params int[] numbers)
    {
        int sum = 0;
        if (numbers != null)
        {
            foreach (int n in numbers)
            {
                sum += n;
            }
        }
        return sum;
    }

    private static int Sum(IEnumerable<int> numbers)
    {
        int sum = 0;
        if (numbers != null)
        {
            foreach (int n in numbers)
            {
                sum += n;
            }
        }
        return sum;
    }
}

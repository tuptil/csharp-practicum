using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task09_ArrayStats : TaskBase
{
    public Task09_ArrayStats() : base(
        "9. Массивы: min/max/sum/avg",
        "Для массива чисел найти минимум, максимум, сумму и среднее.",
        "Заполнить массив случайными числами 1–100, размер 20",
        "Реализовать без LINQ",
        "Оформить 4 отдельных метода",
        "Пустой массив обработать без падения")
    {
    }

    public override void Run()
    {
        int[] arr = new int[20];
        Random rnd = new Random();
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rnd.Next(1, 101);
        }

        Console.Write("Массив: ");
        for (int i = 0; i < arr.Length; i++)
        {
            if (i > 0) Console.Write(", ");
            Console.Write(arr[i]);
        }
        Console.WriteLine();

        Console.WriteLine($"Min: {FindMin(arr)}");
        Console.WriteLine($"Max: {FindMax(arr)}");
        Console.WriteLine($"Sum: {FindSum(arr)}");
        Console.WriteLine($"Avg: {FindAverage(arr):F2}");

        int[] empty = Array.Empty<int>();
        Console.WriteLine($"Пустой массив -> Min: {FindMin(empty)}, Max: {FindMax(empty)}, Sum: {FindSum(empty)}, Avg: {FindAverage(empty)}");
    }

    private static int FindMin(int[] arr)
    {
        if (arr == null || arr.Length == 0) return 0;
        int min = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] < min) min = arr[i];
        }
        return min;
    }

    private static int FindMax(int[] arr)
    {
        if (arr == null || arr.Length == 0) return 0;
        int max = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max) max = arr[i];
        }
        return max;
    }

    private static int FindSum(int[] arr)
    {
        if (arr == null || arr.Length == 0) return 0;
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];
        }
        return sum;
    }

    private static double FindAverage(int[] arr)
    {
        if (arr == null || arr.Length == 0) return 0;
        return (double)FindSum(arr) / arr.Length;
    }
}

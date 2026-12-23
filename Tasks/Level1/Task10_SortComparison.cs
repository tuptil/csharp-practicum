using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task10_SortComparison : TaskBase
{
    public Task10_SortComparison() : base(
        "10. Сортировка пузырьком + вставками",
        "Отсортировать массив двумя алгоритмами и замерить время.",
        "Реализовать BubbleSort и InsertionSort",
        "Без LINQ и Array.Sort",
        "Замерить время через Stopwatch на 10 000 элементов",
        "Вывести оба времени")
    {
    }

    public override void Run()
    {
        const int size = 10000;
        int[] arrBubble = new int[size];
        int[] arrInsertion = new int[size];
        Random rnd = new Random();

        for (int i = 0; i < size; i++)
        {
            int value = rnd.Next(1, 100000);
            arrBubble[i] = value;
            arrInsertion[i] = value;
        }

        Stopwatch sw = new Stopwatch();
        sw.Start();
        BubbleSort(arrBubble);
        sw.Stop();
        long bubbleTime = sw.ElapsedMilliseconds;

        sw.Restart();
        InsertionSort(arrInsertion);
        sw.Stop();
        long insertionTime = sw.ElapsedMilliseconds;

        Console.WriteLine($"BubbleSort:    {bubbleTime} мс");
        Console.WriteLine($"InsertionSort: {insertionTime} мс");

        bool equal = true;
        for (int i = 0; i < size; i++)
        {
            if (arrBubble[i] != arrInsertion[i])
            {
                equal = false;
                break;
            }
        }
        Console.WriteLine($"Массивы отсортированы одинаково: {equal}");

        Console.Write("Первые 10 элементов: ");
        for (int i = 0; i < 10; i++)
        {
            if (i > 0) Console.Write(", ");
            Console.Write(arrBubble[i]);
        }
        Console.WriteLine();

        Console.Write("Последние 10 элементов: ");
        for (int i = size - 10; i < size; i++)
        {
            if (i > size - 10) Console.Write(", ");
            Console.Write(arrBubble[i]);
        }
        Console.WriteLine();
    }

    private static void BubbleSort(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - 1 - i; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }

    private static void InsertionSort(int[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            int key = arr[i];
            int j = i - 1;
            while (j >= 0 && arr[j] > key)
            {
                arr[j + 1] = arr[j];
                j--;
            }
            arr[j + 1] = key;
        }
    }
}

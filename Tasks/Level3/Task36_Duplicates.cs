using System.Linq;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task36_Duplicates : TaskBase
{
    public Task36_Duplicates() : base(
        "36. Дубликаты в List (HashSet + GroupBy)",
        "Найти дубликаты в списке чисел двумя способами.",
        "Способ 1: HashSet<int> с проверкой Contains",
        "Способ 2: LINQ GroupBy(x => x).Where(g => g.Count() > 1)",
        "Оба способа отдельными методами",
        "Продемонстрировать на списке с повторяющимися значениями")
    {
    }

    public override void Run()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 2, 4, 5, 1, 6, 7, 3, 8, 8 };
        List<int> byHashSet = FindDuplicatesHashSet(numbers);
        List<int> byLinq = FindDuplicatesLinq(numbers);

        Console.WriteLine($"Список: {string.Join(", ", numbers)}");
        Console.WriteLine($"HashSet: {string.Join(", ", byHashSet)}");
        Console.WriteLine($"LINQ:    {string.Join(", ", byLinq)}");
        Console.WriteLine($"Совпадают: {byHashSet.SequenceEqual(byLinq)}");
    }

    private static List<int> FindDuplicatesHashSet(List<int> numbers)
    {
        HashSet<int> seen = new HashSet<int>();
        HashSet<int> duplicates = new HashSet<int>();
        foreach (int n in numbers)
        {
            if (!seen.Add(n))
            {
                duplicates.Add(n);
            }
        }
        return duplicates.OrderBy(x => x).ToList();
    }

    private static List<int> FindDuplicatesLinq(List<int> numbers)
    {
        return numbers
            .GroupBy(x => x)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .OrderBy(x => x)
            .ToList();
    }
}

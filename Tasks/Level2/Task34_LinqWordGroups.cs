using System.Linq;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task34_LinqWordGroups : TaskBase
{
    public Task34_LinqWordGroups() : base(
        "34. LINQ: группировка слов по первой букве",
        "Сгруппировать слова по первой букве.",
        "Список слов 10+",
        "GroupBy(w => w[0])",
        "Отсортировать группы по первой букве",
        "Внутри группы — отсортировать слова")
    {
    }

    public override void Run()
    {
        List<string> words = new List<string>
        {
            "арбуз", "банан", "апельсин", "берёза", "вишня",
            "автомобиль", "борт", "весна", "ананас", "буква",
            "ветер", "арка", "банан"
        };

        var groups = words.GroupBy(w => w[0]).OrderBy(g => g.Key);
        foreach (var group in groups)
        {
            var sorted = group.OrderBy(w => w);
            Console.WriteLine($"{group.Key}: {string.Join(", ", sorted)}");
        }
    }
}

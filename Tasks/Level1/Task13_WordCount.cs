using System.Linq;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task13_WordCount : TaskBase
{
    public Task13_WordCount() : base(
        "13. Счётчик вхождений слов (Dictionary)",
        "Посчитать, сколько раз каждое слово встречается в тексте.",
        "Использовать Dictionary<string, int>",
        "Разбить текст по пробелам и знакам пунктуации",
        "Привести слова к нижнему регистру",
        "Вывести пары, отсортированные по убыванию количества")
    {
    }

    public override void Run()
    {
        string text = "Кот и пёс. Кот, пёс и мышка! Мышка и кот - друзья. Кот спит, а пёс и мышка играют. Кот, кот, кот?";
        Console.WriteLine($"Текст: {text}");

        char[] separators = { ' ', ',', '.', '!', '?', ';', ':', '-', '\n', '\r', '\t' };
        string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (string word in words)
        {
            string lower = word.ToLower();
            if (counts.ContainsKey(lower))
            {
                counts[lower]++;
            }
            else
            {
                counts[lower] = 1;
            }
        }

        foreach (var pair in counts.OrderByDescending(p => p.Value).ThenBy(p => p.Key))
        {
            Console.WriteLine($"{pair.Key} -> {pair.Value}");
        }
    }
}

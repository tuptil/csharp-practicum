using System.Reflection;
using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;

public sealed class MenuRunner
{
    private readonly List<ITask> _tasks;

    public MenuRunner()
    {
        _tasks = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => typeof(ITask).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .Select(t => (ITask)Activator.CreateInstance(t))
            .OrderBy(GetNumber)
            .ToList();
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("=== Практикум по C# ===");
            Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
            Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
            Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите уровень: ");

            string input = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();
            if (input == "0" || input == "q") break;

            switch (input)
            {
                case "1": RunLevel(1); break;
                case "2": RunLevel(2); break;
                case "3": RunLevel(3); break;
                default: Console.WriteLine("Неверный выбор."); break;
            }
        }
    }

    private void RunLevel(int level)
    {
        int min = level == 1 ? 1 : level == 2 ? 16 : 36;
        int max = level == 1 ? 15 : level == 2 ? 35 : 50;

        List<ITask> levelTasks = _tasks
            .Where(t => GetNumber(t) >= min && GetNumber(t) <= max)
            .ToList();

        new LevelMenu(level, levelTasks).Run();
    }

    private static int GetNumber(ITask task)
    {
        string name = task.GetType().Name;
        if (name.Length >= 6 && name.StartsWith("Task") && int.TryParse(name.Substring(4, 2), out int number))
            return number;
        return 0;
    }
}
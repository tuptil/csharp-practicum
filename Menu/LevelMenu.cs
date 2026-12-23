using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;

public sealed class LevelMenu
{
    private readonly int _level;
    private readonly List<ITask> _tasks;

    public LevelMenu(int level, List<ITask> tasks)
    {
        _level = level;
        _tasks = tasks;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine($"--- Уровень {_level} ---");
            foreach (ITask task in _tasks)
            {
                Console.WriteLine($"{GetNumber(task)}. {task.Title}");
            }
            Console.WriteLine("0. Назад");
            Console.Write("Выберите задание: ");

            string input = (Console.ReadLine() ?? string.Empty).Trim();
            if (input == "0") return;

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Неверный выбор.");
                continue;
            }

            ITask selected = _tasks.FirstOrDefault(t => GetNumber(t) == choice);
            if (selected == null)
            {
                Console.WriteLine("Задание не найдено.");
                continue;
            }

            ConsoleHelper.PrintTaskHeader(selected);
            try
            {
                selected.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка выполнения: {ex.Message}");
            }

            ConsoleHelper.Pause();
        }
    }

    private static int GetNumber(ITask task)
    {
        string name = task.GetType().Name;
        if (name.Length >= 6 && name.StartsWith("Task") && int.TryParse(name.Substring(4, 2), out int number))
            return number;
        return 0;
    }
}
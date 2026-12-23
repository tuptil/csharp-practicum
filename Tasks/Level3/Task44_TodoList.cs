using System.IO;
using System.Linq;
using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task44_TodoList : TaskBase
{
    public Task44_TodoList() : base(
        "44. Мини-проект «Todo List» (классы + JSON)",
        "Консольное приложение для списка задач с сохранением в JSON.",
        "Классы: TaskItem, TaskRepository, TaskService",
        "CRUD: добавить, вывести все, отметить выполненной, удалить",
        "Сохранение/загрузка через System.Text.Json (tasks.json)",
        "Меню с выбором действий и обработка ошибок")
    {
    }

    public override void Run()
    {
        TaskService service = new TaskService();

        while (true)
        {
            Console.WriteLine("Todo List:");
            Console.WriteLine("1. Добавить задачу");
            Console.WriteLine("2. Показать все");
            Console.WriteLine("3. Отметить выполненной");
            Console.WriteLine("4. Удалить");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            string input = (Console.ReadLine() ?? string.Empty).Trim();
            if (input == "0") break;

            switch (input)
            {
                case "1":
                    Console.Write("Название: ");
                    service.Add(Console.ReadLine() ?? string.Empty);
                    break;
                case "2":
                    foreach (TaskItem item in service.GetAll())
                    {
                        Console.WriteLine($"{item.Id}. [{(item.IsDone ? "x" : " ")}] {item.Title}");
                    }
                    break;
                case "3":
                    int doneId = ConsoleHelper.ReadInt("ID: ");
                    service.MarkDone(doneId);
                    break;
                case "4":
                    int deleteId = ConsoleHelper.ReadInt("ID: ");
                    service.Delete(deleteId);
                    break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }
    }

    private sealed class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsDone { get; set; }
    }

    private sealed class TaskRepository
    {
        private readonly string _path = "tasks.json";

        public List<TaskItem> Load()
        {
            if (!File.Exists(_path))
            {
                return new List<TaskItem>();
            }

            try
            {
                string json = File.ReadAllText(_path);
                return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
            }
            catch
            {
                return new List<TaskItem>();
            }
        }

        public void Save(List<TaskItem> tasks)
        {
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_path, json);
        }
    }

    private sealed class TaskService
    {
        private readonly TaskRepository _repo = new TaskRepository();

        public List<TaskItem> GetAll() => _repo.Load();

        public void Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return;
            List<TaskItem> list = _repo.Load();
            int id = list.Count == 0 ? 1 : list.Max(t => t.Id) + 1;
            list.Add(new TaskItem { Id = id, Title = title, IsDone = false });
            _repo.Save(list);
        }

        public void MarkDone(int id)
        {
            List<TaskItem> list = _repo.Load();
            TaskItem item = list.FirstOrDefault(t => t.Id == id);
            if (item != null)
            {
                item.IsDone = true;
                _repo.Save(list);
            }
        }

        public void Delete(int id)
        {
            List<TaskItem> list = _repo.Load();
            list.RemoveAll(t => t.Id == id);
            _repo.Save(list);
        }
    }
}

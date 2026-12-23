using System.Linq;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task33_LinqEmployees : TaskBase
{
    public Task33_LinqEmployees() : base(
        "33. LINQ: сотрудники (top-3, avg по отделу, фильтр)",
        "Выполнить LINQ-запросы по списку сотрудников.",
        "Класс Employee: Name, Age, Salary, Department",
        "Список из 10+ сотрудников",
        "Топ-3 по зарплате, средняя по отделу, сотрудники старше 30")
    {
    }

    public override void Run()
    {
        List<Employee> employees = new List<Employee>
        {
            new Employee("Анна", 28, 80000m, "IT"),
            new Employee("Борис", 35, 65000m, "HR"),
            new Employee("Виктор", 42, 95000m, "IT"),
            new Employee("Галина", 31, 70000m, "Sales"),
            new Employee("Дмитрий", 25, 55000m, "IT"),
            new Employee("Елена", 38, 90000m, "Finance"),
            new Employee("Жанна", 29, 62000m, "Sales"),
            new Employee("Игорь", 45, 110000m, "IT"),
            new Employee("Ксения", 33, 75000m, "HR"),
            new Employee("Леонид", 27, 58000m, "Finance"),
            new Employee("Мария", 36, 85000m, "Sales"),
            new Employee("Николай", 40, 100000m, "Finance")
        };

        Console.WriteLine("Топ-3 по зарплате:");
        foreach (Employee e in employees.OrderByDescending(e => e.Salary).Take(3))
        {
            Console.WriteLine(e);
        }

        Console.WriteLine("Средняя зарплата по отделам:");
        var avgByDept = employees
            .GroupBy(e => e.Department)
            .Select(group => new { Department = group.Key, AverageSalary = group.Average(e => e.Salary) })
            .OrderBy(x => x.Department);

        foreach (var item in avgByDept)
        {
            Console.WriteLine($"{item.Department}: {item.AverageSalary:F2}");
        }

        Console.WriteLine("Сотрудники старше 30:");
        foreach (Employee e in employees.Where(e => e.Age > 30))
        {
            Console.WriteLine(e);
        }
    }

    private sealed class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public string Department { get; set; }

        public Employee(string name, int age, decimal salary, string department)
        {
            Name = name;
            Age = age;
            Salary = salary;
            Department = department;
        }

        public override string ToString() => $"{Name} ({Department}, {Age} лет, зарплата {Salary:F2})";
    }
}

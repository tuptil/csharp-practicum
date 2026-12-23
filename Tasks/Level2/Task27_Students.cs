using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task27_Students : TaskBase
{
    public Task27_Students() : base(
        "27. IComparable / IComparer<T> для Student",
        "Научить Student сортироваться.",
        "Student: Name, AverageGrade",
        "IComparable<Student> — по среднему баллу по убыванию",
        "ByNameComparer : IComparer<Student> — по имени",
        "Продемонстрировать обе сортировки")
    {
    }

    public override void Run()
    {
        List<Student> students = new List<Student>
        {
            new Student("Анна", 4.8),
            new Student("Борис", 3.9),
            new Student("Виктор", 4.5),
            new Student("Галина", 5.0),
            new Student("Дмитрий", 3.2)
        };

        Console.WriteLine("По среднему баллу (убывание):");
        students.Sort();
        foreach (Student s in students)
        {
            Console.WriteLine(s);
        }

        Console.WriteLine("По имени:");
        students.Sort(new ByNameComparer());
        foreach (Student s in students)
        {
            Console.WriteLine(s);
        }
    }

    private sealed class Student : IComparable<Student>
    {
        public string Name { get; set; }
        public double AverageGrade { get; set; }

        public Student(string name, double averageGrade)
        {
            Name = name;
            AverageGrade = averageGrade;
        }

        public int CompareTo(Student other)
        {
            if (other == null) return 1;
            return other.AverageGrade.CompareTo(AverageGrade);
        }

        public override string ToString() => $"{Name} ({AverageGrade:F2})";
    }

    private sealed class ByNameComparer : IComparer<Student>
    {
        public int Compare(Student x, Student y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return string.Compare(x.Name, y.Name, StringComparison.CurrentCulture);
        }
    }
}

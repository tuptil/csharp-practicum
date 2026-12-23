using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task28_Point : TaskBase
{
    public Task28_Point() : base(
        "28. Equals / GetHashCode для Point",
        "Переопределить Equals и GetHashCode для класса Point(x, y).",
        "Реализовать IEquatable<Point>",
        "Проверить, что две точки с одинаковыми координатами равны",
        "Проверить в HashSet<Point>, что дубликат не увеличивает Count")
    {
    }

    public override void Run()
    {
        Point p1 = new Point(1, 2);
        Point p2 = new Point(1, 2);
        Point p3 = new Point(3, 4);

        Console.WriteLine($"p1.Equals(p2) = {p1.Equals(p2)}");
        Console.WriteLine($"p1.Equals(p3) = {p1.Equals(p3)}");

        HashSet<Point> set = new HashSet<Point> { p1, p2, p3 };
        Console.WriteLine($"HashSet Count = {set.Count}");
    }

    private sealed class Point : IEquatable<Point>
    {
        public int X { get; }
        public int Y { get; }

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public bool Equals(Point other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return X == other.X && Y == other.Y;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Point);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + X.GetHashCode();
                hash = hash * 23 + Y.GetHashCode();
                return hash;
            }
        }

        public override string ToString() => $"({X}, {Y})";
    }
}

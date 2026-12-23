using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task25_Shapes : TaskBase
{
    public Task25_Shapes() : base(
        "25. Интерфейс IShape + сортировка фигур",
        "Реализовать интерфейс фигур и отсортировать их по площади.",
        "IShape с Area() и Perimeter()",
        "Circle, Rectangle, Triangle реализуют IShape",
        "List<IShape> из 5+ фигур",
        "Отсортировать по площади и вывести до/после")
    {
    }

    public override void Run()
    {
        List<IShape> shapes = new List<IShape>
        {
            new Circle(3),
            new Rectangle(4, 5),
            new Triangle(3, 4, 5),
            new Circle(1.5),
            new Rectangle(2, 10),
            new Triangle(5, 5, 6)
        };

        Console.WriteLine("До сортировки:");
        foreach (IShape shape in shapes)
        {
            Console.WriteLine($"{shape.GetType().Name}: площадь {shape.Area():F2}, периметр {shape.Perimeter():F2}");
        }

        shapes.Sort((x, y) => x.Area().CompareTo(y.Area()));

        Console.WriteLine("После сортировки:");
        foreach (IShape shape in shapes)
        {
            Console.WriteLine($"{shape.GetType().Name}: площадь {shape.Area():F2}, периметр {shape.Perimeter():F2}");
        }
    }

    private interface IShape
    {
        double Area();
        double Perimeter();
    }

    private sealed class Circle : IShape
    {
        public double Radius { get; }
        public Circle(double radius) { Radius = radius; }
        public double Area() => Math.PI * Radius * Radius;
        public double Perimeter() => 2 * Math.PI * Radius;
    }

    private sealed class Rectangle : IShape
    {
        public double Width { get; }
        public double Height { get; }
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }
        public double Area() => Width * Height;
        public double Perimeter() => 2 * (Width + Height);
    }

    private sealed class Triangle : IShape
    {
        public double A { get; }
        public double B { get; }
        public double C { get; }
        public Triangle(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }
        public double Area()
        {
            double s = (A + B + C) / 2.0;
            return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
        }
        public double Perimeter() => A + B + C;
    }
}

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task03_Calculator : TaskBase
{
    public Task03_Calculator() : base(
        "3. Калькулятор с делением на ноль",
        "Принимает два числа и оператор, выводит результат.",
        "Оператор обрабатывать через switch",
        "Деление на ноль обработать без падения",
        "Некорректный оператор — вывести «Неизвестная операция»")
    {
    }

    public override void Run()
    {
        double a = ConsoleHelper.ReadDouble("Введите первое число: ");
        Console.Write("Введите оператор (+ - * /): ");
        string opLine = Console.ReadLine() ?? "";
        char op = opLine.Length > 0 ? opLine[0] : '?';
        double b = ConsoleHelper.ReadDouble("Введите второе число: ");

        switch (op)
        {
            case '+':
                Console.WriteLine($"Результат: {a + b}");
                break;
            case '-':
                Console.WriteLine($"Результат: {a - b}");
                break;
            case '*':
                Console.WriteLine($"Результат: {a * b}");
                break;
            case '/':
                if (b == 0)
                {
                    Console.WriteLine("Ошибка: деление на ноль.");
                }
                else
                {
                    Console.WriteLine($"Результат: {a / b}");
                }
                break;
            default:
                Console.WriteLine("Неизвестная операция");
                break;
        }
    }
}

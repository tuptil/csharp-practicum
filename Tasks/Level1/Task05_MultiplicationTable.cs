using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task05_MultiplicationTable : TaskBase
{
    public Task05_MultiplicationTable() : base(
        "5. Таблица умножения 10×10",
        "Вывести таблицу умножения 10×10.",
        "Использовать вложенные циклы for",
        "Выровнять столбцы",
        "Заголовки строк и столбцов приветствуются")
    {
    }

    public override void Run()
    {
        Console.Write("    ");
        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"{i,4}");
        }
        Console.WriteLine();
        Console.WriteLine(new string('-', 44));

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"{i,2} |");
            for (int j = 1; j <= 10; j++)
            {
                Console.Write($"{i * j,4}");
            }
            Console.WriteLine();
        }
    }
}

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task11_MatrixDiagonal : TaskBase
{
    public Task11_MatrixDiagonal() : base(
        "11. Диагональ матрицы N×N",
        "Найти сумму элементов главной диагонали матрицы.",
        "Размер N вводится пользователем, минимум 2",
        "Матрица заполняется случайными числами",
        "Сумма считается без LINQ в одном цикле for",
        "Вывести матрицу и сумму")
    {
    }

    public override void Run()
    {
        int n = ConsoleHelper.ReadInt("Введите N (минимум 2): ");
        if (n < 2)
        {
            Console.WriteLine("Ошибка: N должно быть >= 2.");
            return;
        }

        int[,] matrix = new int[n, n];
        Random rnd = new Random();

        Console.WriteLine($"Матрица {n}x{n}:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matrix[i, j] = rnd.Next(1, 10);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        int diagonalSum = 0;
        for (int i = 0; i < n; i++)
        {
            diagonalSum += matrix[i, i];
        }

        Console.WriteLine($"Сумма главной диагонали: {diagonalSum}");
    }
}

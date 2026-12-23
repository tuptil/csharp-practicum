using System.Threading;
using System.Threading.Tasks;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task42_Cancellation : TaskBase
{
    public Task42_Cancellation() : base(
        "42. CancellationToken — отмена через 2 сек",
        "Реализовать долгую операцию с поддержкой отмены.",
        "async Task LongOperationAsync(CancellationToken token)",
        "Цикл с Task.Delay(500, token) 10 раз",
        "В Main создать CancellationTokenSource и отменить через 2 секунды",
        "Обработать OperationCanceledException и вывести «операция отменена»")
    {
    }

    public override void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private static async Task RunAsync()
    {
        using CancellationTokenSource cts = new CancellationTokenSource();
        Task operation = LongOperationAsync(cts.Token);
        await Task.Delay(2000);
        cts.Cancel();

        try
        {
            await operation;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Операция отменена");
        }
    }

    private static async Task LongOperationAsync(CancellationToken token)
    {
        for (int i = 0; i < 10; i++)
        {
            await Task.Delay(500, token);
            Console.WriteLine($"Шаг {i + 1}/10");
        }
    }
}

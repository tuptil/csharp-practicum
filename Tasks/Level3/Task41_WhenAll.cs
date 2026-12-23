using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task41_WhenAll : TaskBase
{
    public Task41_WhenAll() : base(
        "41. Task.WhenAll — параллельно 10 задач",
        "Запустить 10 задач параллельно и сравнить с последовательным выполнением.",
        "Task<int> WorkAsync(int id) — Task.Delay(500), возвращает id",
        "Последовательный запуск 10 задач с await",
        "Параллельный запуск через Task.WhenAll",
        "Замерить время обоих вариантов через Stopwatch")
    {
    }

    public override void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private static async Task RunAsync()
    {
        Stopwatch sw = Stopwatch.StartNew();

        List<int> sequential = new List<int>();
        for (int i = 0; i < 10; i++)
        {
            sequential.Add(await WorkAsync(i));
        }
        sw.Stop();
        Console.WriteLine($"Последовательно: {sw.ElapsedMilliseconds} мс");

        sw.Restart();
        Task<int>[] tasks = Enumerable.Range(0, 10).Select(WorkAsync).ToArray();
        int[] parallel = await Task.WhenAll(tasks);
        sw.Stop();
        Console.WriteLine($"Параллельно: {sw.ElapsedMilliseconds} мс");
        Console.WriteLine($"Результаты равны: {sequential.SequenceEqual(parallel)}");
    }

    private static async Task<int> WorkAsync(int id)
    {
        await Task.Delay(500);
        return id;
    }
}

using System.Threading.Tasks;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task40_AsyncDownload : TaskBase
{
    public Task40_AsyncDownload() : base(
        "40. async/await + обработка исключений",
        "Асинхронный метод с эмуляцией «скачивания».",
        "async Task<string> DownloadAsync(string url) с Task.Delay(1000)",
        "Если url пустой — бросить ArgumentException",
        "В Main вызвать через await внутри try/catch",
        "Продемонстрировать успешный и ошибочный вызов")
    {
    }

    public override void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private static async Task RunAsync()
    {
        try
        {
            Console.WriteLine(await DownloadAsync("https://example.com"));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            Console.WriteLine(await DownloadAsync(""));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private static async Task<string> DownloadAsync(string url)
    {
        await Task.Delay(1000);
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("URL пустой", nameof(url));
        }
        return $"Данные с {url}";
    }
}

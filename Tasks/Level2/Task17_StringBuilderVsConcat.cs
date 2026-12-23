using System.Diagnostics;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task17_StringBuilderVsConcat : TaskBase
{
    public Task17_StringBuilderVsConcat() : base(
        "17. StringBuilder vs конкатенация",
        "Сравнить производительность конкатенации и StringBuilder.",
        "Собрать строку из 10 000 чисел двумя способами",
        "Замерить время через Stopwatch",
        "Вывести оба времени и разницу",
        "Объяснить, почему StringBuilder быстрее")
    {
    }

    public override void Run()
    {
        const int count = 10000;
        Stopwatch sw = new Stopwatch();

        sw.Start();
        string concat = "";
        for (int i = 0; i < count; i++)
        {
            concat += i;
        }
        sw.Stop();
        double concatMs = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < count; i++)
        {
            sb.Append(i);
        }
        sw.Stop();
        double sbMs = sw.Elapsed.TotalMilliseconds;

        string sbResult = sb.ToString();

        Console.WriteLine($"Конкатенация: {concatMs:F2} мс");
        Console.WriteLine($"StringBuilder: {sbMs:F2} мс");
        Console.WriteLine($"Разница: {Math.Abs(concatMs - sbMs):F2} мс");
        Console.WriteLine($"Результаты равны: {concat == sbResult}");
        Console.WriteLine("StringBuilder быстрее, потому что не создаёт новую строку при каждом добавлении.");
    }
}

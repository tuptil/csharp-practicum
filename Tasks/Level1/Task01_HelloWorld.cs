using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task01_HelloWorld : TaskBase
{
    public Task01_HelloWorld() : base(
        "1. Hello, World + текущая дата",
        "Вывести приветствие и текущую дату.",
        "Использовать Console.WriteLine",
        "Дату получить через DateTime.Now и отформатировать как dd.MM.yyyy",
        "Вывести две строки")
    {
    }

    public override void Run()
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy"));
    }
}

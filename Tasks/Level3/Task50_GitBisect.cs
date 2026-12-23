using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task50_GitBisect : TaskBase
{
    public Task50_GitBisect() : base(
        "50. Git: симуляция bisect (поиск «плохого» коммита)",
        "Найти «плохой» коммит через git bisect.",
        "Репозиторий с 10+ коммитами",
        "В одном из средних коммитов намеренно сломать функцию",
        "git bisect start, bad, good <hash>",
        "Найти плохой коммит и завершить git bisect reset")
    {
    }

    public override void Run()
    {
        Console.WriteLine("Последние коммиты:");
        GitHelper.RunReadOnly("log --oneline -20");
        Console.WriteLine();
        Console.WriteLine("Команды: git bisect start -> git bisect bad -> git bisect good <hash> -> ... -> git bisect reset");
    }
}

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task46_GitStash : TaskBase
{
    public Task46_GitStash() : base(
        "46. Git: git stash / stash pop",
        "Продемонстрировать работу со stash.",
        "Внести незакоммиченные изменения",
        "git stash и git stash list",
        "Переключиться на другую ветку и вернуться",
        "git stash pop и сохранить вывод в git-notes.md")
    {
    }

    public override void Run()
    {
        Console.WriteLine("Текущий stash list:");
        GitHelper.RunReadOnly("stash list");
        Console.WriteLine();
        Console.WriteLine("Команды: git stash -> git stash list -> git checkout ... -> git stash pop");
    }
}

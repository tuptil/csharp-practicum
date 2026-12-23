using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task47_GitRebase : TaskBase
{
    public Task47_GitRebase() : base(
        "47. Git: rebase -i (сквош коммитов)",
        "Объединить несколько коммитов в один.",
        "Ветка feature/squash-demo",
        "4 маленьких коммита",
        "git rebase -i HEAD~4 и squash в один",
        "Сохранить git log --oneline до и после в git-notes.md")
    {
    }

    public override void Run()
    {
        Console.WriteLine("Текущий log:");
        GitHelper.RunReadOnly("log --oneline --graph --all");
        Console.WriteLine();
        Console.WriteLine("Команды: git checkout -b feature/squash-demo -> 4 коммита -> git rebase -i HEAD~4");
    }
}

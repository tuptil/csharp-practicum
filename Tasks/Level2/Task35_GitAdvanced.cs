using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task35_GitAdvanced : TaskBase
{
    public Task35_GitAdvanced() : base(
        "35. Git: .gitignore, .editorconfig, PR, Conventional Commits, rebase",
        "Пройти продвинутый git-сценарий.",
        ".gitignore и .editorconfig отдельным коммитом",
        "Ветка feature/task-35 и 2–3 коммита по Conventional Commits",
        "Pull Request в main и squash-merge",
        "Ветка feature/rebase-demo, 3 коммита и rebase -i squash",
        "Сохранить git log --oneline после rebase в git-notes.md")
    {
    }

    public override void Run()
    {
        Console.WriteLine("Read-only вывод веток:");
        GitHelper.RunReadOnly("branch -a");
        Console.WriteLine();
        Console.WriteLine("Read-only вывод последних коммитов:");
        GitHelper.RunReadOnly("log --oneline -10");
        Console.WriteLine();
        Console.WriteLine("Сценарий: .gitignore, .editorconfig, PR, squash-merge, rebase -i, git-notes.md.");
    }
}

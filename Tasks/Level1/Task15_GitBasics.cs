using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task15_GitBasics : TaskBase
{
    public Task15_GitBasics() : base(
        "15. Git: репозиторий → ветка → merge → конфликт",
        "Продемонстрировать базовый git-сценарий с конфликтом.",
        "git init, 2–3 коммита",
        "Ветка feature/git-basics и merge в main",
        "Смоделировать конфликт в README.md и разрешить его",
        "Сохранить git log --graph --oneline --all в git-notes.md")
    {
    }

    public override void Run()
    {
        Console.WriteLine("Read-only вывод текущего git log:");
        GitHelper.RunReadOnly("log --graph --oneline --all");
        Console.WriteLine();
        Console.WriteLine("Сценарий: git init, ветка feature/git-basics, merge, конфликт в README.md, git-notes.md.");
    }
}

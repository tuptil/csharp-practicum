using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task49_GitReflog : TaskBase
{
    public Task49_GitReflog() : base(
        "49. Git: восстановление через reflog",
        "Удалить коммит и восстановить его.",
        "Сделать коммит",
        "git reset --hard HEAD~1",
        "Найти хеш через git reflog",
        "Восстановить через git reset --hard <hash> и сохранить вывод")
    {
    }

    public override void Run()
    {
        Console.WriteLine("Reflog:");
        GitHelper.RunReadOnly("reflog --oneline -20");
        Console.WriteLine();
        Console.WriteLine("Команды: git reset --hard HEAD~1 -> git reflog -> git reset --hard <hash>");
    }
}

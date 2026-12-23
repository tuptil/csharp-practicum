using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task48_GitTags : TaskBase
{
    public Task48_GitTags() : base(
        "48. Git: теги (v1.0.0)",
        "Поставить аннотированный тег.",
        "git tag -a v1.0.0 -m \"Release v1.0.0\"",
        "git push origin v1.0.0",
        "Показать git tag и git show v1.0.0",
        "Сохранить вывод в git-notes.md")
    {
    }

    public override void Run()
    {
        Console.WriteLine("Теги:");
        GitHelper.RunReadOnly("tag -n");
        Console.WriteLine();
        Console.WriteLine("Информация о теге v1.0.0:");
        GitHelper.RunReadOnly("show v1.0.0 --stat");
    }
}

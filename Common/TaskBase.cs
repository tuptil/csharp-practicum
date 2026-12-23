namespace CSharpPracticum.Common;

public abstract class TaskBase : ITask
{
    protected TaskBase(string title, string description, params string[] requirements)
    {
        Title = title;
        Description = description;
        Requirements = requirements;
    }

    public string Title { get; }
    public string Description { get; }
    public string[] Requirements { get; }
    public abstract void Run();
}
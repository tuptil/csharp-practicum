using System.IO;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task31_Disposable : TaskBase
{
    public Task31_Disposable() : base(
        "31. IDisposable + using",
        "Реализовать IDisposable для класса, работающего с файлом.",
        "FileWriter с полем StreamWriter",
        "Реализовать Dispose() — закрыть StreamWriter",
        "Продемонстрировать использование через using",
        "Дополнительно: using-декларация (using var)")
    {
    }

    public override void Run()
    {
        string path = Path.Combine(Path.GetTempPath(), "task31_filewriter.txt");

        using (FileWriter fw = new FileWriter(path))
        {
            fw.WriteLine("Первая запись");
            fw.WriteLine("Вторая строка");
        }

        {
            using var fw2 = new FileWriter(path, true);
            fw2.WriteLine("Запись после using");
        }

        string content = File.ReadAllText(path);
        Console.WriteLine("Содержимое файла:");
        Console.WriteLine(content);
    }

    private sealed class FileWriter : IDisposable
    {
        private readonly StreamWriter _writer;
        private bool _disposed;

        public FileWriter(string path, bool append = false)
        {
            _writer = new StreamWriter(path, append);
        }

        public void WriteLine(string text)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(FileWriter));
            }
            _writer.WriteLine(text);
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _writer.Dispose();
                _disposed = true;
            }
        }
    }
}

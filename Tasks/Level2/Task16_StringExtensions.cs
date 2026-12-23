using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task16_StringExtensions : TaskBase
{
    public Task16_StringExtensions() : base(
        "16. Методы расширения для string",
        "Реализовать extension-методы IsPalindrome, WordCount, ReverseString.",
        "Класс StringExtensions статический",
        "Методы public static с this string первым параметром",
        "Продемонстрировать вызов на 2–3 строках")
    {
    }

    public override void Run()
    {
        string s1 = "abc";
        string s2 = "А роза упала на лапу Азора";
        string s3 = "Hello world from C#";
        string s4 = "hello";

        Console.WriteLine($"ReverseString(\"{s1}\") = {s1.ReverseString()}");
        Console.WriteLine($"IsPalindrome(\"{s2}\") = {s2.IsPalindrome()}");
        Console.WriteLine($"WordCount(\"{s3}\") = {s3.WordCount()}");
        Console.WriteLine($"IsPalindrome(\"{s4}\") = {s4.IsPalindrome()}");
    }
}

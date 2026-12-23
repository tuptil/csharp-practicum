using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task38_ListVsLinkedList : TaskBase
{
    public Task38_ListVsLinkedList() : base(
        "38. List<T> vs LinkedList<T> (бенчмарк)",
        "Сравнить вставку в середину List<T> и LinkedList<T>.",
        "Создать коллекции по 100 000 элементов",
        "Вставить 1000 элементов в середину каждой",
        "Замерить время через Stopwatch",
        "Объяснить результат в комментарии")
    {
    }

    public override void Run()
    {
        const int size = 100000;
        const int inserts = 1000;

        List<int> list = new List<int>(size);
        LinkedList<int> linked = new LinkedList<int>();
        for (int i = 0; i < size; i++)
        {
            list.Add(i);
            linked.AddLast(i);
        }

        Stopwatch sw = new Stopwatch();

        sw.Start();
        for (int i = 0; i < inserts; i++)
        {
            list.Insert(list.Count / 2, i);
        }
        sw.Stop();
        long listTime = sw.ElapsedMilliseconds;

        sw.Restart();
        LinkedListNode<int> middle = linked.First;
        for (int i = 0; i < linked.Count / 2 && middle != null; i++)
        {
            middle = middle.Next;
        }
        for (int i = 0; i < inserts && middle != null; i++)
        {
            linked.AddAfter(middle, i);
        }
        sw.Stop();
        long linkedTime = sw.ElapsedMilliseconds;

        Console.WriteLine($"List<T>:        {listTime} мс");
        Console.WriteLine($"LinkedList<T>:  {linkedTime} мс");
        Console.WriteLine("LinkedList быстрее на вставке по известному узлу, но медленнее на поиске по индексу.");
    }
}

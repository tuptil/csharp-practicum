using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task19_MyStackQueue : TaskBase
{
    public Task19_MyStackQueue() : base(
        "19. Свой стек/очередь на массиве",
        "Реализовать MyStack<T> и MyQueue<T> на массиве.",
        "Стек: Push, Pop, Peek, Count, IsEmpty",
        "Очередь: Enqueue, Dequeue, Peek, Count, IsEmpty",
        "При переполнении расширять массив вдвое",
        "Pop/Dequeue на пустой коллекции бросают InvalidOperationException")
    {
    }

    public override void Run()
    {
        MyStack<int> stack = new MyStack<int>();
        for (int i = 1; i <= 5; i++)
        {
            stack.Push(i * 10);
        }

        Console.WriteLine($"Стек: Count={stack.Count}, Peek={stack.Peek()}");
        Console.WriteLine($"Pop={stack.Pop()}, Count={stack.Count}");
        Console.WriteLine($"IsEmpty={stack.IsEmpty}");

        while (!stack.IsEmpty)
        {
            stack.Pop();
        }

        try
        {
            stack.Pop();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Ошибка стека: {ex.Message}");
        }

        MyQueue<string> queue = new MyQueue<string>();
        string[] letters = { "a", "b", "c", "d", "e" };
        foreach (string letter in letters)
        {
            queue.Enqueue(letter);
        }

        Console.WriteLine($"Очередь: Count={queue.Count}, Peek={queue.Peek()}");
        Console.WriteLine($"Dequeue={queue.Dequeue()}, Count={queue.Count}");
        Console.WriteLine($"IsEmpty={queue.IsEmpty}");

        while (!queue.IsEmpty)
        {
            queue.Dequeue();
        }

        try
        {
            queue.Dequeue();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Ошибка очереди: {ex.Message}");
        }
    }

    private sealed class MyStack<T>
    {
        private T[] _items = new T[4];
        public int Count { get; private set; }
        public bool IsEmpty => Count == 0;

        public void Push(T item)
        {
            if (Count == _items.Length)
            {
                Array.Resize(ref _items, _items.Length * 2);
            }
            _items[Count++] = item;
        }

        public T Pop()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Стек пуст");
            }
            T item = _items[--Count];
            _items[Count] = default;
            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Стек пуст");
            }
            return _items[Count - 1];
        }
    }

    private sealed class MyQueue<T>
    {
        private T[] _items = new T[4];
        private int _head;
        private int _tail;
        public int Count { get; private set; }
        public bool IsEmpty => Count == 0;

        public void Enqueue(T item)
        {
            if (Count == _items.Length)
            {
                Resize(_items.Length * 2);
            }
            _items[_tail] = item;
            _tail = (_tail + 1) % _items.Length;
            Count++;
        }

        private void Resize(int newSize)
        {
            T[] newItems = new T[newSize];
            for (int i = 0; i < Count; i++)
            {
                newItems[i] = _items[(_head + i) % _items.Length];
            }
            _items = newItems;
            _head = 0;
            _tail = Count;
        }

        public T Dequeue()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Очередь пуста");
            }
            T item = _items[_head];
            _items[_head] = default;
            _head = (_head + 1) % _items.Length;
            Count--;
            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Очередь пуста");
            }
            return _items[_head];
        }
    }
}

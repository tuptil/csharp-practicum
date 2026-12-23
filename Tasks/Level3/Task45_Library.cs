using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task45_Library : TaskBase
{
    public Task45_Library() : base(
        "45. Мини-проект «Библиотека» + юнит-тесты",
        "Классы библиотеки и тесты ключевых сценариев.",
        "Book, Reader, Library",
        "Выдача и возврат книги, лимит 3 книги на читателя",
        "Книга уже выдана / лимит превышен — бросать исключения",
        "Написать 5+ юнит-тестов и все должны проходить")
    {
    }

    public override void Run()
    {
        RunTests();
    }

    private static void RunTests()
    {
        Library library = new Library();
        Book book1 = new Book { Title = "Книга 1", Author = "Автор 1" };
        Book book2 = new Book { Title = "Книга 2", Author = "Автор 2" };
        Book book3 = new Book { Title = "Книга 3", Author = "Автор 3" };
        Book book4 = new Book { Title = "Книга 4", Author = "Автор 4" };
        library.AddBook(book1);
        library.AddBook(book2);
        library.AddBook(book3);
        library.AddBook(book4);

        Reader reader = new Reader { Name = "Читатель" };

        library.Borrow(reader, book1);
        Assert(reader.BorrowedBooks.Count == 1 && !book1.IsAvailable, "Выдача книги");

        bool unavailableThrown = false;
        try
        {
            library.Borrow(new Reader { Name = "Другой" }, book1);
        }
        catch (InvalidOperationException)
        {
            unavailableThrown = true;
        }
        Assert(unavailableThrown, "Повторная выдача уже выданной книги");

        library.Borrow(reader, book2);
        library.Borrow(reader, book3);

        bool limitThrown = false;
        try
        {
            library.Borrow(reader, book4);
        }
        catch (InvalidOperationException)
        {
            limitThrown = true;
        }
        Assert(limitThrown, "Лимит 3 книги");

        library.Return(reader, book1);
        Assert(reader.BorrowedBooks.Count == 2 && book1.IsAvailable, "Возврат книги");

        bool notBorrowedThrown = false;
        try
        {
            library.Return(reader, book4);
        }
        catch (InvalidOperationException)
        {
            notBorrowedThrown = true;
        }
        Assert(notBorrowedThrown, "Возврат книги, которую не брали");
    }

    private static void Assert(bool condition, string name)
    {
        Console.WriteLine($"{name}: {(condition ? "PASS" : "FAIL")}");
    }

    private sealed class Book
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
    }

    private sealed class Reader
    {
        public string Name { get; set; } = string.Empty;
        public List<Book> BorrowedBooks { get; } = new List<Book>();
    }

    private sealed class Library
    {
        public List<Book> Books { get; } = new List<Book>();

        public void AddBook(Book book)
        {
            Books.Add(book);
        }

        public void Borrow(Reader reader, Book book)
        {
            if (!book.IsAvailable)
            {
                throw new InvalidOperationException("Книга уже выдана.");
            }

            if (reader.BorrowedBooks.Count >= 3)
            {
                throw new InvalidOperationException("Лимит 3 книги.");
            }

            book.IsAvailable = false;
            reader.BorrowedBooks.Add(book);
        }

        public void Return(Reader reader, Book book)
        {
            if (!reader.BorrowedBooks.Contains(book))
            {
                throw new InvalidOperationException("Книга не была взята.");
            }

            reader.BorrowedBooks.Remove(book);
            book.IsAvailable = true;
        }
    }
}

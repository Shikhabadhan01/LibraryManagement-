using LibraryConsoleApp.Data;
using LibraryConsoleApp.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main()
    {
        using var db = new LibraryDbContext();
        db.Database.EnsureCreated(); // Ensures table exists

        while (true)
        {
            Console.WriteLine("\n=== Library Management System ===");
            Console.WriteLine("1. List all available books");
            Console.WriteLine("2. Borrow a book");
            Console.WriteLine("3. Return a book");
            Console.WriteLine("4. Add a book");
            Console.WriteLine("5. Exit");
            Console.Write("Choose option: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ListBooks(db);
                    break;
                case "2":
                    BorrowBook(db);
                    break;
                case "3":
                    ReturnBook(db);
                    break;
                case "4":
                    AddBook(db);
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid option! Try again.");
                    break;
            }
        }
    }

    static void ListBooks(LibraryDbContext db)
    {
        var books = db.Books.Where(b => b.IsAvailable).ToList();
        if (books.Count == 0)
        {
            Console.WriteLine("No books available right now.");
            return;
        }

        Console.WriteLine("\nID | Title | Author | Year | Available");
        foreach (var b in books)
        {
            Console.WriteLine($"{b.Id} | {b.Title} | {b.Author} | {b.PublishedYear} | {b.IsAvailable}");
        }
    }

    static void BorrowBook(LibraryDbContext db)
    {
        ListBooks(db);
        Console.Write("\nEnter the ID of the book to borrow: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var book = db.Books.Find(id);
            if (book == null || !book.IsAvailable)
            {
                Console.WriteLine("Book is not available!");
                return;
            }

            book.IsAvailable = false;
            db.SaveChanges();
            Console.WriteLine($"You have borrowed '{book.Title}' by {book.Author}");
        }
    }

    static void ReturnBook(LibraryDbContext db)
    {
        var books = db.Books.Where(b => !b.IsAvailable).ToList();
        if (books.Count == 0)
        {
            Console.WriteLine("No books to return!");
            return;
        }

        Console.WriteLine("\nBorrowed Books:");
        foreach (var b in books)
        {
            Console.WriteLine($"{b.Id} | {b.Title} | {b.Author}");
        }

        Console.Write("\nEnter the ID of the book to return: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var book = db.Books.Find(id);
            if (book == null || book.IsAvailable)
            {
                Console.WriteLine("Invalid book ID!");
                return;
            }

            book.IsAvailable = true;
            db.SaveChanges();
            Console.WriteLine($"You have returned '{book.Title}'");
        }
    }

    static void AddBook(LibraryDbContext db)
    {
        var book = new Book();
        Console.Write("Title: ");
        book.Title = Console.ReadLine() ?? "";
        Console.Write("Author: ");
        book.Author = Console.ReadLine() ?? "";
        Console.Write("Published Year: ");
        book.PublishedYear = int.Parse(Console.ReadLine() ?? "0");
        book.IsAvailable = true;

        db.Books.Add(book);
        db.SaveChanges();
        Console.WriteLine("Book added successfully!");
    }
}

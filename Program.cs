using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

class Book : IComparable<Book>
{
    public string Title;
    public string Author;
    public int Year;

    public Book(string author, string title, int year)
    {
        Author = author;
        Title = title;
        Year = year;
    }

    public int CompareTo(Book other)
    {
        if (other == null) return 1;

        int byAuthor = string.Compare(Author, other.Author, StringComparison.Ordinal);
        if (byAuthor != 0) return byAuthor;

        int byTitle = string.Compare(Title, other.Title, StringComparison.Ordinal);
        if (byTitle != 0) return byTitle;

        return Year.CompareTo(other.Year);
    }

    public bool Equals(Book other)
    {
        return other != null &&
               string.Equals(Title, other.Title, StringComparison.Ordinal) &&
               string.Equals(Author, other.Author, StringComparison.Ordinal);
    }
    public override bool Equals(object obj) => Equals(obj as Book);


    public override int GetHashCode()
    {
        int h1 = Title == null ? 0 : Title.GetHashCode();
        int h2 = Author == null ? 0 : Author.GetHashCode();
        return h1 ^ h2;
    }

    public override string ToString() => $" {Author}, \"{Title}\", ({Year})";
}

public static class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<Book> books = new List<Book>
        {
            new Book("Brody", "The hell Vaas", 2013),
            new Book("Chipski", "Wear", 2017),
            new Book("Sapkowski", "Ostatnie życzenie", 1990),
            new Book("Tolkien", "Hobbit", 1977),
        };

        Console.WriteLine("Sort(): ");
        books.Sort();
        foreach (var b in books)
            Console.WriteLine(b);

        Console.WriteLine("\nBinarySearch: ");

        Book truly = new Book("Sapkowski", "Ostatnie życzenie", 1990);
        Book untruly = new Book("ReallyTolkien", "Nonsense", 1999);

        int idx1 = books.BinarySearch(truly);
        int idx2 = books.BinarySearch(untruly);

        if (idx1 >= 0)
            Console.WriteLine($"Індекс книг \"{truly.Title}\" в books: {idx1}");
        else
            Console.WriteLine($"Книгу \"{truly.Title}\" в books не знайдено");

        if (idx2 >= 0)
            Console.WriteLine($"Індекс книг \"{untruly.Title}\" в books: {idx2}");
        else
            Console.WriteLine($"Книгу \"{untruly.Title}\" в books не знайдено");
    }
}

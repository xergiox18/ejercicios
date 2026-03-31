using System;
using System.Collections.Generic;

public interface ILoanable
{
    void Lend(string user);
    void Return();
    bool IsAvailable { get; }
}

public abstract class LibraryMaterial
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int PublicationYear { get; set; }

    public LibraryMaterial(string title, string author, int year)
    {
        Title = title;
        Author = author;
        PublicationYear = year;
    }

    public abstract string GetDescription();
}

public class Book : LibraryMaterial, ILoanable
{
    public int Pages { get; set; }
    public bool IsAvailable { get; private set; } = true;
    public string CurrentUser { get; private set; }

    public Book(string t, string a, int y, int p) : base(t, a, y) => Pages = p;

    public override string GetDescription() => $"Book: {Title} by {Author} ({Pages} pages)";

    public void Lend(string user)
    {
        if (!IsAvailable) throw new InvalidOperationException("El libro ya fue prestado");
        IsAvailable = false;
        CurrentUser = user;
    }

    public void Return()
    {
        IsAvailable = true;
        CurrentUser = null;
    }
}

public class Magazine : LibraryMaterial, ILoanable
{
    public int IssueNumber { get; set; }
    public bool IsAvailable { get; private set; } = true;

    public Magazine(string t, string a, int y, int i) : base(t, a, y) => IssueNumber = i;

    public override string GetDescription() => $"Magazine: {Title} - Issue #{IssueNumber}";

    public void Lend(string user) => IsAvailable = false;
    public void Return() => IsAvailable = true;
}

public class Library
{
    private List<LibraryMaterial> inventory = new List<LibraryMaterial>();

    public void Add(LibraryMaterial material) => inventory.Add(material);

    public void ShowAvailable()
    {
        foreach (var m in inventory)
        {
            if (m is ILoanable { IsAvailable: true })
                Console.WriteLine(m.GetDescription());
        }
    }
}

class Program
{
    static void Main()
    {
        Library library = new Library();
        Book book1 = new Book("El hobbit", "J.R.R. Tolkien", 1937, 310);
        Book book2 = new Book("1984", "George Orwell", 1949, 328);
        Magazine mag1 = new Magazine("Club nintendo", "Varios", 2000, 12);

        library.Add(book1);
        library.Add(book2);
        library.Add(mag1);

        library.ShowAvailable();

        try
        {
            book1.Lend("Sergio");
            book1.Lend("Andr�s");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        book1.Return();
        library.ShowAvailable();
    }
}
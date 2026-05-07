using IPG203_LibrarySystem.Utilities;

namespace IPG203_LibrarySystem.Models;

public abstract class LibraryItem : ILibraryItem
{
    private readonly int id;
    private string title;
    private string author;
    private bool isBorrowed;

    public static int TotalItems { get; private set; }

    public int Id => id;

    public string Title
    {
        get => title;
        set
        {
            if (LibraryValidator.IsValidText(value))
            {
                title = value;
            }
        }
    }

    public string Author
    {
        get => author;
        set
        {
            if (LibraryValidator.IsValidText(value))
            {
                author = value;
            }
        }
    }

    public bool IsBorrowed => isBorrowed;

    protected LibraryItem(int id, string title, string author)
    {
        if (!LibraryValidator.IsValidId(id))
        {
            throw new ArgumentException("Id must be greater than zero.");
        }

        if (!LibraryValidator.IsValidText(title) || !LibraryValidator.IsValidText(author))
        {
            throw new ArgumentException("Title and author cannot be empty.");
        }

        this.id = id;
        this.title = title;
        this.author = author;
        isBorrowed = false;
        TotalItems++;
    }

    public virtual void Borrow()
    {
        isBorrowed = true;
    }

    public virtual void ReturnItem()
    {
        isBorrowed = false;
    }

    public abstract string GetItemType();
    public abstract decimal CalculateLateFee(int delayedDays);

    public virtual void PrintInfo()
    {
        string status = IsBorrowed ? "Borrowed" : "Available";
        Console.WriteLine($"{GetItemType()} #{Id}: {Title} - {Author} ({status})");
    }
}

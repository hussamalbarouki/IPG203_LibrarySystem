namespace IPG203_LibrarySystem.Models;

public class Book : LibraryItem
{
    private int pagesCount;

    public int PagesCount
    {
        get => pagesCount;
        set
        {
            if (value > 0)
            {
                pagesCount = value;
            }
        }
    }

    public Book(int id, string title, string author, int pagesCount)
        : base(id, title, author)
    {
        PagesCount = pagesCount;
    }

    public override string GetItemType()
    {
        return "Book";
    }

    public override decimal CalculateLateFee(int delayedDays)
    {
        return delayedDays <= 0 ? 0 : delayedDays * 500;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"  Pages: {PagesCount}, Late fee per day: 500 SYP");
    }
}

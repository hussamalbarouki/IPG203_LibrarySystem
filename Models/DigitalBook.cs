namespace IPG203_LibrarySystem.Models;

public class DigitalBook : LibraryItem
{
    private double fileSizeMb;

    public double FileSizeMb
    {
        get => fileSizeMb;
        set
        {
            if (value > 0)
            {
                fileSizeMb = value;
            }
        }
    }

    public DigitalBook(int id, string title, string author, double fileSizeMb)
        : base(id, title, author)
    {
        FileSizeMb = fileSizeMb;
    }

    public override string GetItemType()
    {
        return "Digital Book";
    }

    public override decimal CalculateLateFee(int delayedDays)
    {
        return delayedDays <= 0 ? 0 : delayedDays * 150;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"  File size: {FileSizeMb} MB, Late fee per day: 150 SYP");
    }
}

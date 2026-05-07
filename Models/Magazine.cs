namespace IPG203_LibrarySystem.Models;

public class Magazine : LibraryItem
{
    private int issueNumber;

    public int IssueNumber
    {
        get => issueNumber;
        set
        {
            if (value > 0)
            {
                issueNumber = value;
            }
        }
    }

    public Magazine(int id, string title, string author, int issueNumber)
        : base(id, title, author)
    {
        IssueNumber = issueNumber;
    }

    public override string GetItemType()
    {
        return "Magazine";
    }

    public override decimal CalculateLateFee(int delayedDays)
    {
        return delayedDays <= 0 ? 0 : delayedDays * 300;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"  Issue number: {IssueNumber}, Late fee per day: 300 SYP");
    }
}

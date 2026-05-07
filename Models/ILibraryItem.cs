namespace IPG203_LibrarySystem.Models;

public interface ILibraryItem
{
    void Borrow();
    void ReturnItem();
    decimal CalculateLateFee(int delayedDays);
    void PrintInfo();
}

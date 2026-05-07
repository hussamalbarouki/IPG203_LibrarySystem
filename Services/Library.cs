using IPG203_LibrarySystem.Models;
using IPG203_LibrarySystem.Utilities;

namespace IPG203_LibrarySystem.Services;

public class Library
{
    private readonly List<LibraryItem> items;

    public event LibraryNotificationHandler? LibraryNotification;

    public Library()
    {
        items = new List<LibraryItem>();
    }

    public void AddItem(LibraryItem item)
    {
        items.Add(item);
    }

    public LibraryItem? FindItemById(int id)
    {
        foreach (LibraryItem item in items)
        {
            if (item.Id == id)
            {
                return item;
            }
        }

        return null;
    }

    public void BorrowItem(int id)
    {
        LibraryItem? item = FindItemById(id);

        if (item == null)
        {
            OnLibraryNotification($"Item with id {id} was not found.");
            return;
        }

        if (item.IsBorrowed)
        {
            OnLibraryNotification($"{item.Title} is already borrowed.");
            return;
        }

        item.Borrow();
        OnLibraryNotification($"{item.Title} has been borrowed.");
    }

    public void ReturnItem(int id, int delayedDays)
    {
        LibraryItem? item = FindItemById(id);

        if (item == null)
        {
            OnLibraryNotification($"Item with id {id} was not found.");
            return;
        }

        item.ReturnItem();

        if (!LibraryValidator.IsValidDelayedDays(delayedDays))
        {
            OnLibraryNotification("Delayed days cannot be negative.");
            return;
        }

        decimal fee = item.CalculateLateFee(delayedDays);
        if (fee > 0)
        {
            OnLibraryNotification($"{item.Title} was returned late. Fee: {fee} SYP.");
        }
        else
        {
            OnLibraryNotification($"{item.Title} was returned with no late fee.");
        }
    }

    public void PrintAllItems()
    {
        foreach (LibraryItem item in items)
        {
            item.PrintInfo();
        }
    }

    private void OnLibraryNotification(string message)
    {
        LibraryNotification?.Invoke(message);
    }
}

using IPG203_LibrarySystem.Models;
using IPG203_LibrarySystem.Services;

Console.WriteLine("IPG203 Library System");
Console.WriteLine("---------------------");

Library library = new Library();
library.LibraryNotification += ShowNotification;

LibraryItem book = new Book(1, "C# Basics", "SVU Teacher", 220);
LibraryItem magazine = new Magazine(2, "Technology Today", "Tech Group", 15);
LibraryItem digitalBook = new DigitalBook(3, "Object Oriented Notes", "IPG203 Team", 8.5);

library.AddItem(book);
library.AddItem(magazine);
library.AddItem(digitalBook);

bool isRunning = true;

while (isRunning)
{
    PrintMenu();
    Console.Write("Choose an option: ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine("\nAll library items:");
            library.PrintAllItems();
            Console.WriteLine($"\nTotal items created: {LibraryItem.TotalItems}");
            break;

        case "2":
            Console.Write("Enter item id to borrow: ");
            library.BorrowItem(ReadNumber());
            break;

        case "3":
            Console.Write("Enter item id to return: ");
            int returnId = ReadNumber();
            Console.Write("Enter delayed days: ");
            int delayedDays = ReadNumber();
            library.ReturnItem(returnId, delayedDays);
            break;

        case "4":
            Console.WriteLine("\nLate fee demo for 2 delayed days:");
            foreach (LibraryItem item in new List<LibraryItem> { book, magazine, digitalBook })
            {
                Console.WriteLine($"{item.GetItemType()}: {item.CalculateLateFee(2)} SYP");
            }
            break;

        case "5":
            isRunning = false;
            Console.WriteLine("Program closed.");
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }

    Console.WriteLine();
}

static void PrintMenu()
{
    Console.WriteLine("1. Show all items");
    Console.WriteLine("2. Borrow item");
    Console.WriteLine("3. Return item");
    Console.WriteLine("4. Show polymorphism fee demo");
    Console.WriteLine("5. Exit");
}

static int ReadNumber()
{
    string? input = Console.ReadLine();

    if (int.TryParse(input, out int number))
    {
        return number;
    }

    return -1;
}

static void ShowNotification(string message)
{
    Console.WriteLine($"[Library Notice] {message}");
}

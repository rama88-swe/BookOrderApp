using System;
using System.Threading.Tasks;

Console.Write("Enter your name: ");
string customerName = Console.ReadLine() ?? string.Empty;

double bookPrice = 5;
int bookCount = ReadBookCount();

double total = CalculateTotal(bookCount, bookPrice);

Console.WriteLine();
DisplayOrder(customerName, bookCount, total);

Console.WriteLine();
await ConfirmOrderAsync();

static int ReadBookCount()
{
    Console.Write("Enter the number of books: ");
    string? input = Console.ReadLine();

    try
    {
        return Convert.ToInt32(input);
    }
    catch (FormatException)
    {
        Console.WriteLine("Invalid input. Please enter a number.");
        return 0;
    }
}

static double CalculateTotal(int bookCount, double bookPrice)
{
    return bookCount * bookPrice;
}

static void DisplayOrder(string customerName, int bookCount, double total)
{
    Console.WriteLine($"Customer: {customerName}");
    Console.WriteLine($"Number of Books: {bookCount}");
    Console.WriteLine($"Total Price: {total}");
}

static async Task ConfirmOrderAsync()
{
    Console.WriteLine("Confirming order...");
    await Task.Delay(1000);
    Console.WriteLine("Order confirmed.");
}

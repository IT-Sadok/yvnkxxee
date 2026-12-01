namespace Library.Commands;

public static class ConsoleHelper
{
    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;

            Console.WriteLine($"Invalid input. Enter a number from {min} to {max}.\n");
        }
    }

    public static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Input text can't be empty or whitespace.\n");
        }
    }

    public static void PrintResult(bool isSuccess, string successMessage, string errorMessage)
    {
        Console.ForegroundColor = isSuccess ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine(isSuccess ? successMessage : errorMessage);
        Console.ResetColor();
    }

    public static void PrintBookInfo(Book? book)
    {
        if (book is null)
        {
            Console.WriteLine("Book was not found.");
            return;
        }

        Console.WriteLine($"Title: {book.Title}\n" +
                          $"Author: {book.Author}\n" +
                          $"Year: {book.Year}\n" +
                          $"Code: ISBN-{book.Code}\n" +
                          $"Status: {book.Status}\n");
    }

    public static void PressAnyKeyToContinue()
    {
        Console.Write("\nPress any key to continue...");
        Console.ReadKey(true);
    }
    
    public static void PrintMenu()
    {
        Console.WriteLine("\n========== LIBRARY MENU ==========");
        Console.WriteLine("1. Add book to library");
        Console.WriteLine("2. Delete book from library");
        Console.WriteLine("3. Find book by author");
        Console.WriteLine("4. Find book by title");
        Console.WriteLine("5. View all books in the library");
        Console.WriteLine("6. Hand the book to the reader");
        Console.WriteLine("7. Return the book to the library");
        Console.WriteLine("0. Exit");
        Console.WriteLine("==================================");
    }
    
    public static void ClearConsole() => Console.Clear();

    public static void PrintExeptionMessage(string message) => Console.WriteLine(message);
}
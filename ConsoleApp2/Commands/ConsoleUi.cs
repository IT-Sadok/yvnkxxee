using ConsoleApp2.Models;

namespace ConsoleApp2.Commands;


public static class ConsoleUi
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
    
    public static void PrintBookInfo(Book? book)
    {
        if (book is null)
        {
            Console.WriteLine("Book was not found.");
            return;
        }

        Console.WriteLine($"Title: {book.Title}\n" +
                          $"Author: {book.Author}\n" +
                          $"Code: ISBN-{book.Id}\n" +
                          $"Count of changes: {book.Counter}\n");
    }

    public static void PressAnyKeyToContinue()
    {
        Console.Write("\nPress any key to continue...");
        Console.ReadKey(true);
    }
    
    public static void PrintMenu()
    {
        ClearConsole();
        
        Console.WriteLine("\n========== LIBRARY MENU ==========");
        Console.WriteLine("1. Add book to library");
        Console.WriteLine("2. View all books in the library");
        Console.WriteLine("3. Change book title");
        Console.WriteLine("4. Change book author");
        Console.WriteLine("5. Launching 100 tasks that fills the library");
        Console.WriteLine("6. Launching 100 tasks that change titles");
        Console.WriteLine("7. Launching 100 tasks that change their authors");
        Console.WriteLine("0. Exit");
        Console.WriteLine("==================================");
    }
    
    public static void EmptyLibraryError() =>  Console.WriteLine("Library is empty."); 
    
    public static void ClearConsole() => Console.Clear();

}
using Library;

var repository = new JsonBookRepository("books.json", "data");
LibraryService library = new LibraryService(repository, repository);

bool isRunning = true;

while (isRunning)
{
    PrintMenu();
    int choice = ReadInt("Choose an option: ", 0, 7);
    Console.WriteLine();
    
    try
    {
        switch (choice)
        {
            case 1:
                AddBook(library);
                break;
            case 2:
                DeleteBook(library);
                break;
            case 3:
                GetBookByAuthor(library);
                break;
            case 4:
                GetBookByTitle(library);
                break;
            case 5:
                ViewAllBooks(library);
                break;
            case 6:
                GiveBook(library);
                break;
            case 7:
                ReturnBook(library);
                break;
            case 0:
                isRunning = false;
                Console.WriteLine("Exiting...");
                break;
        }
    }
    catch (ArgumentOutOfRangeException e)
    {
        Console.WriteLine(e.Message);
    }
    catch (ArgumentException e)
    {
        Console.WriteLine(e.Message);
    }
    catch (NullReferenceException e)
    {
        Console.WriteLine($"Error: {e.Message}");
    }
    
    
}




static void PrintMenu()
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
static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            return value;

        Console.WriteLine($"Invalid input. Enter a number from {min} to {max}.\n");
    }
}

static string ReadString(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if(!string.IsNullOrWhiteSpace(input))
            return input.Trim();
        
        Console.WriteLine("Input text can't be empty or whitespace.\n");
    }
}

static void PrintResult(bool isSuccess, string successMessage, string errorMessage)
{
    Console.ForegroundColor = isSuccess ? ConsoleColor.Green : ConsoleColor.Red;
    
    Console.Write(isSuccess ? successMessage : errorMessage);
    Console.ResetColor();

}

static void BookInfo(Book? book)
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

static void ConsoleClear() => Console.Clear();

static void PressAnyKeyToContinue()
{
    Console.Write("\nPress any key to continue...");
    Console.ReadKey(true);
}

static void AddBook(LibraryService libraryService)
{
    ConsoleClear();
    
    var title = ReadString("Title: ");
    var author = ReadString("Author: ");
    var year = ReadInt("Year: ", 1, DateTime.Now.Year);
    var code = ReadString("Code: ");
    
    var isSuccess = libraryService.AddBook(title, author, year, code);
    PrintResult(isSuccess, "Book successfully added.", "Book not added.");
}

static void DeleteBook(LibraryService libraryService)
{
    ConsoleClear();
    
    var code = ReadString("Code: ");
    
    var isSuccess = libraryService.DeleteBook(code);
    PrintResult(isSuccess, "Book successfully deleted.", "Book not deleted.");
    
    PressAnyKeyToContinue();
}

static void GetBookByAuthor(LibraryService libraryService)
{
    ConsoleClear();

    string author = ReadString("Author: ");
    Book? book = libraryService.GetBookByAuthor(author);

    BookInfo(book);
    PressAnyKeyToContinue();
}

static void GetBookByTitle(LibraryService libraryService)
{
    ConsoleClear();

    var title = ReadString("Title: ");
    Book? book = libraryService.GetBookByTitle(title);
    
    BookInfo(book);
    PressAnyKeyToContinue();
}

static void ViewAllBooks(LibraryService libraryService)
{
    ConsoleClear();

    if(libraryService.GetAllBooks().Count == 0) 
        Console.WriteLine("Library is empty.");   
    
    foreach (var book in libraryService.GetAllBooks().Values)
        BookInfo(book);
    
    PressAnyKeyToContinue();
}

static void GiveBook(LibraryService libraryService)
{
    ConsoleClear();

    var code = ReadString("Code: ");
    
    Console.WriteLine(libraryService.GiveBook(code) ? "Book successfully given" : "Book not given.");
    
    PressAnyKeyToContinue();
}

static void ReturnBook(LibraryService libraryService)
{
    ConsoleClear();
    
    var code = ReadString("Code: ");
    
    Console.WriteLine(libraryService.ReturnBook(code) ? "Book successfully returned" : "Book not returned.");
    
    PressAnyKeyToContinue();

}
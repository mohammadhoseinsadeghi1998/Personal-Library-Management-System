using PersonalLibraryManagementSystem.Helpers;
using PersonalLibraryManagementSystem.Managers;
using PersonalLibraryManagementSystem.Models;
LibraryManager libraryManager = new LibraryManager();
// Books
// libraryManager.AddItem(new Book(libraryManager.FindEmptyIndex(), "Clean Code", "Robert C. Martin", 464));
// libraryManager.AddItem(new Book(libraryManager.FindEmptyIndex(), "The Pragmatic Programmer", "David Thomas and Andrew Hunt", 320));
// libraryManager.AddItem(new Book(libraryManager.FindEmptyIndex(), "Code Complete", "Steve McConnell", 960));
// libraryManager.AddItem(new Book(libraryManager.FindEmptyIndex(), "Head First C#", "Andrew Stellman and Jennifer Greene", 785));
// libraryManager.AddItem(new Book(libraryManager.FindEmptyIndex(), "C# 12 in a Nutshell", "Joseph Albahari", 1086));
// libraryManager.AddItem(new Book(libraryManager.FindEmptyIndex(), "The C# Player's Guide", "R. B. Whitaker", 489));
// Magazines
// libraryManager.AddItem(new Magazine(libraryManager.FindEmptyIndex(), "National Geographic", "National Geographic Partners", 1));
// libraryManager.AddItem(new Magazine(libraryManager.FindEmptyIndex(), "Scientific American", "Springer Nature", 1));
// libraryManager.AddItem(new Magazine(libraryManager.FindEmptyIndex(), "Harvard Business Review", "Harvard Business Publishing", 1));
// libraryManager.AddItem(new Magazine(libraryManager.FindEmptyIndex(), "Foreign Affairs", "Council on Foreign Relations", 1));
// libraryManager.AddItem(new Magazine(libraryManager.FindEmptyIndex(), "IEEE Spectrum", "IEEE", 1));
// libraryManager.AddItem(new Magazine(libraryManager.FindEmptyIndex(), "ACM Queue", "Association for Computing Machinery", 1));


while (true)
{
    Console.Clear();
    ConsoleColors.WriteColoredLine("Library Management System", ConsoleColor.Yellow);
    Console.WriteLine();
    Console.WriteLine("[1] Add Book                   [2] Add Magazine");
    Console.WriteLine("[3] Display All Items          [4] Search Item");
    Console.WriteLine("[5] Borrow Item                [6] Return Item");
    Console.WriteLine("[7] Remove Item                [8] Display Available Items");
    Console.WriteLine("[9] Library Statistics         [0] Exit");
    Console.WriteLine();
    Console.Write("Please select an option [1-9] (0 to exit) : ");
    if (!int.TryParse(Console.ReadLine(), out int option))
    {
        Console.WriteLine();
        ConsoleColors.WriteColoredLine("The input is invalid. An integer between 0 and 9 must be entered.", ConsoleColor.Red);
        ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
        Console.ReadKey();
        continue;
    }
    if (option < 0 || option >= 10)
    {
        Console.WriteLine();
        ConsoleColors.WriteColoredLine("Invalid input. Enter an integer from 0 to 9.", ConsoleColor.Red);
        ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
        Console.ReadKey();
        continue;
    }

    switch (option)
    {
        case 1:
            {
                int index = libraryManager.FindEmptyIndex();
                Console.Clear();
                if (index == -1)
                {
                    ConsoleColors.WriteColoredLine("The library is at full capacity.", ConsoleColor.Red);
                    Console.WriteLine();
                }
                else
                {
                    ConsoleColors.WriteColoredLine("Entering information for a new book", ConsoleColor.DarkYellow);
                    string bookTitle;
                    while (true)
                    {
                        Console.Write("Book Title : ");
                        bookTitle = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(bookTitle))
                        {
                            ConsoleColors.WriteColoredLine("Please enter a book title.", ConsoleColor.Red);
                            Console.WriteLine();
                            continue;
                        }
                        else
                        {
                            bookTitle = bookTitle.Trim();
                            break;
                        }
                    }
                    string authorName;
                    while (true)
                    {
                        Console.Write("Author's Name : ");
                        authorName = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(authorName))
                        {
                            ConsoleColors.WriteColoredLine("Please enter the author's name.", ConsoleColor.Red);
                            Console.WriteLine();
                            continue;
                        }
                        else
                        {
                            authorName = authorName.Trim();
                            break;
                        }
                    }
                    int pageCount;
                    while (true)
                    {
                        Console.Write("Number of Pages : ");
                        if (!int.TryParse(Console.ReadLine(), out pageCount))
                        {
                            ConsoleColors.WriteColoredLine("Invalid input.", ConsoleColor.Red);
                            Console.WriteLine();
                            continue;
                        }
                        if (pageCount <= 0)
                        {
                            ConsoleColors.WriteColoredLine("Enter a positive integer for the page count.", ConsoleColor.Red);
                            Console.WriteLine();
                        }
                        else
                        {
                            break;
                        }

                    }
                    Book newBook = new Book(index, bookTitle, authorName, pageCount);
                    bool addBookStatus = libraryManager.AddItem(newBook);
                    if (addBookStatus)
                    {
                        ConsoleColors.WriteColoredLine($"The book ({bookTitle}) has been successfully added.", ConsoleColor.Green);
                        Console.WriteLine();
                    }
                }
                ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                Console.ReadKey();
                break;
            }
        case 2:
            {
                int index = libraryManager.FindEmptyIndex();
                Console.Clear();
                if (index == -1)
                {
                    ConsoleColors.WriteColoredLine("The library is at full capacity.", ConsoleColor.Red);
                    Console.WriteLine();
                }
                else
                {
                    ConsoleColors.WriteColoredLine("Entering information for a new magazine", ConsoleColor.DarkYellow);
                    string magazineTitle;
                    while (true)
                    {
                        Console.Write("Magazine Title : ");
                        magazineTitle = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(magazineTitle))
                        {
                            ConsoleColors.WriteColoredLine("Please enter a magazine title.", ConsoleColor.Red);
                            Console.WriteLine();
                            continue;
                        }
                        else
                        {
                            magazineTitle = magazineTitle.Trim();
                            break;
                        }
                    }
                    string publisherName;
                    while (true)
                    {
                        Console.Write("Publisher's Name : ");
                        publisherName = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(publisherName))
                        {
                            ConsoleColors.WriteColoredLine("Please enter the publisher's name.", ConsoleColor.Red);
                            Console.WriteLine();
                            continue;
                        }
                        else
                        {
                            publisherName = publisherName.Trim();
                            break;
                        }
                    }
                    int issueNumber;
                    while (true)
                    {
                        Console.Write("Issue Number : ");
                        if (!int.TryParse(Console.ReadLine(), out issueNumber))
                        {
                            ConsoleColors.WriteColoredLine("Invalid input.", ConsoleColor.Red);
                            Console.WriteLine();
                            continue;
                        }
                        if (issueNumber <= 0)
                        {
                            ConsoleColors.WriteColoredLine("Enter a positive integer for the Issue Number.", ConsoleColor.Red);
                            Console.WriteLine();
                        }
                        else
                        {
                            break;
                        }
                    }
                    Magazine newMagazine = new Magazine(index, magazineTitle, publisherName, issueNumber);
                    bool addMagazineStatus = libraryManager.AddItem(newMagazine);
                    if (addMagazineStatus)
                    {
                        ConsoleColors.WriteColoredLine($"The magazine ({magazineTitle}) has been successfully added.", ConsoleColor.Green);
                        Console.WriteLine();
                    }
                }
                ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                Console.ReadKey();
                break;
            }
        case 3:
            {
                Console.Clear();
                libraryManager.DisplayAllItems();
                ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                Console.ReadKey();
                break;
            }
        case 4:
            {
                Console.Clear();
                Console.WriteLine("Which method should be used for the search ?");
                Console.WriteLine("[1] Search By ID      [2] Search By Title");
                Console.WriteLine();
                Console.Write("Please select an option [1-2] : ");
                if (!int.TryParse(Console.ReadLine(), out int searchOption))
                {
                    Console.WriteLine();
                    ConsoleColors.WriteColoredLine("The input is invalid. The input must be 1 or 2.", ConsoleColor.Red);
                    ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                    Console.ReadKey();
                    break;
                }

                if (searchOption < 1 || searchOption > 2)
                {
                    Console.WriteLine();
                    ConsoleColors.WriteColoredLine("The input is invalid. The input must be 1 or 2.", ConsoleColor.Red);
                    ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                    Console.ReadKey();
                    break;
                }
                else
                {
                    switch (searchOption)
                    {
                        case 1:
                            Console.Clear();
                            ConsoleColors.WriteColoredLine("Search by ID", ConsoleColor.DarkYellow);
                            int itemID;
                            while (true)
                            {
                                Console.Write("Enter the ID of the item you are looking for : ");
                                if (!int.TryParse(Console.ReadLine(), out itemID))
                                {
                                    Console.WriteLine();
                                    ConsoleColors.WriteColoredLine("Invalid input.", ConsoleColor.Red);
                                    Console.WriteLine();
                                    continue;
                                }
                                if (itemID <= 0)
                                {
                                    Console.WriteLine();
                                    ConsoleColors.WriteColoredLine("Enter a positive integer for the ID.", ConsoleColor.Red);
                                    Console.WriteLine();
                                }
                                else
                                {
                                    break;
                                }

                            }
                            Console.WriteLine();
                            libraryManager.SearchItemById(itemID);
                            Console.WriteLine();
                            ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                            Console.ReadKey();
                            break;
                        case 2:
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            Console.WriteLine("Search by Title");
                            Console.ResetColor();
                            string searchTitle;
                            while (true)
                            {
                                Console.Write("To search, Enter all or part of the item title : ");
                                searchTitle = Console.ReadLine();
                                if (string.IsNullOrWhiteSpace(searchTitle))
                                {
                                    Console.WriteLine();
                                    ConsoleColors.WriteColoredLine("Please enter all or part of the title.", ConsoleColor.Red);
                                    continue;
                                }
                                else
                                {
                                    searchTitle = searchTitle.Trim();
                                    break;
                                }
                            }
                            Console.WriteLine();
                            libraryManager.SearchItemByTitle(searchTitle);
                            Console.WriteLine();
                            ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                            Console.ReadKey();
                            break;
                    }
                }
                break;
            }
        case 5:
            {
                Console.Clear();
                int itemID;
                while (true)
                {
                    Console.Write("Enter the ID of the book/magazine you wish to borrow : ");
                    if (!int.TryParse(Console.ReadLine(), out itemID))
                    {
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine("Invalid input.", ConsoleColor.Red);
                        Console.WriteLine();
                        continue;
                    }
                    if (itemID <= 0)
                    {
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine("Enter a positive integer for the ID.", ConsoleColor.Red);
                        Console.WriteLine();
                    }
                    else
                    {
                        break;
                    }
                }
                libraryManager.BorrowItem(itemID);
                Console.WriteLine();
                ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                Console.ReadKey();
                break;
            }
        case 6:
            {
                Console.Clear();
                int itemID;
                while (true)
                {
                    Console.Write("Enter the ID of the book/magazine you wish to return : ");
                    if (!int.TryParse(Console.ReadLine(), out itemID))
                    {
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine("Invalid input.", ConsoleColor.Red);
                        Console.WriteLine();
                        continue;
                    }
                    if (itemID <= 0)
                    {
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine("Enter a positive integer for the ID.", ConsoleColor.Red);
                        Console.WriteLine();
                    }
                    else
                    {
                        break;
                    }

                }
                libraryManager.ReturnItem(itemID);
                Console.WriteLine();
                ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                Console.ReadKey();
                break;
            }
        case 7:
            {
                Console.Clear();
                int itemID;
                while (true)
                {
                    Console.Write("Enter the ID of the book/magazine you wish to remove from the library : ");
                    if (!int.TryParse(Console.ReadLine(), out itemID))
                    {
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine("Invalid input.", ConsoleColor.Red);
                        Console.WriteLine();
                        continue;
                    }
                    if (itemID <= 0)
                    {
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine("Enter a positive integer for the ID.", ConsoleColor.Red);
                        Console.WriteLine();
                    }
                    else
                    {
                        break;
                    }

                }
                libraryManager.RemoveItem(itemID);
                Console.WriteLine();
                ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                Console.ReadKey();
                break;
            }
        case 8:
            {
                Console.Clear();
                libraryManager.DisplayAvailableItems();
                Console.WriteLine();
                ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                Console.ReadKey();
                break;
            }
        case 9:
            {
                Console.Clear();
                libraryManager.DisplayStatistics();
                Console.WriteLine();
                ConsoleColors.WriteColoredLine("Press any key to continue...", ConsoleColor.DarkYellow);
                Console.ReadKey();
                break;
            }
        case 0:
            Console.Clear();
            ConsoleColors.WriteColoredLine("GoodBye!", ConsoleColor.DarkYellow);
            return;
    }
}

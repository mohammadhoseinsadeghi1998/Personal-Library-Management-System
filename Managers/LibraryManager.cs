using PersonalLibraryManagementSystem.Models;
using PersonalLibraryManagementSystem.Helpers;

namespace PersonalLibraryManagementSystem.Managers
{
    public class LibraryManager
    {
        private LibraryItem[] items = new LibraryItem[100];

        public int FindEmptyIndex()
        {
            for (int index = 0; index < items.Length; index++)
            {
                if (items[index] is null)
                    return index;
            }
            return -1;
        }

        public bool AddItem(LibraryItem libraryItem)
        {
            if (libraryItem is null)
            {
                ConsoleColors.WriteColoredLine("Failed to add the item to the library.", ConsoleColor.Red);
                return false;
            }

            if (libraryItem.Id < 0 || libraryItem.Id >= items.Length)
            {
                ConsoleColors.WriteColoredLine("Failed to add the item to the library.", ConsoleColor.Red);
                return false;
            }

            if (items[libraryItem.Id] is not null)
            {
                ConsoleColors.WriteColoredLine("The selected ID is already in use.", ConsoleColor.Red);
                return false;
            }

            items[libraryItem.Id] = libraryItem;
            return true;
        }

        public void DisplayAllItems()
        {
            if (CountTotalItems() == 0)
            {
                ConsoleColors.WriteColoredLine("The library is empty.", ConsoleColor.Red);
                return;
            }
            foreach (LibraryItem item in items)
            {
                if (item is null)
                {
                    continue;
                }
                else
                {
                    item.DisplayDetails();
                    Console.WriteLine();
                }
            }
        }

        public void SearchItemById(int displayId)
        {
            if (displayId >= 1 && displayId <= items.Length)
            {
                LibraryItem item = items[displayId - 1];
                if (item is null)
                {
                    ConsoleColors.WriteColoredLine("The book/magazine with the specified ID was not found.", ConsoleColor.Red);
                }
                else
                {
                    item.DisplayDetails();
                }
            }
            else
            {
                ConsoleColors.WriteColoredLine("The input is invalid.", ConsoleColor.Red);
            }
        }

        public void SearchItemByTitle(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                ConsoleColors.WriteColoredLine("Please enter a title.", ConsoleColor.Red);
                return;
            }
            int itemFound = 0;
            foreach (LibraryItem item in items)
            {
                if (item is null)
                {
                    continue;
                }
                else if (item.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                {
                    item.DisplayDetails();
                    Console.WriteLine();
                    itemFound++;
                }
            }
            if (itemFound == 0)
            {
                ConsoleColors.WriteColoredLine("No matching items found.", ConsoleColor.Red);
            }
        }

        public void BorrowItem(int displayId)
        {
            if (displayId >= 1 && displayId <= items.Length)
            {
                if (items[displayId - 1] is not null)
                {
                    if (items[displayId - 1].Status == ItemStatus.Available)
                    {
                        items[displayId - 1].Status = ItemStatus.Borrowed;
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine($"Status change completed successfully.\r\nTitle : {items[displayId - 1].Title}", ConsoleColor.Green);
                    }
                    else
                    {
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine("This item is already borrowed.", ConsoleColor.Red);
                    }
                }
                else
                {
                    Console.WriteLine();
                    ConsoleColors.WriteColoredLine("Item not found.", ConsoleColor.Red);
                }
            }
            else
            {
                Console.WriteLine();
                ConsoleColors.WriteColoredLine("Invalid item ID.", ConsoleColor.Red);
            }
        }

        public void ReturnItem(int displayId)
        {
            if (displayId >= 1 && displayId <= items.Length)
            {
                if (items[displayId - 1] is not null)
                {
                    if (items[displayId - 1].Status == ItemStatus.Borrowed)
                    {
                        items[displayId - 1].Status = ItemStatus.Available;
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine($"Item returned successfully.\r\nTitle : {items[displayId - 1].Title}", ConsoleColor.Green);
                    }
                    else
                    {
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine("This item is not borrowed.", ConsoleColor.Red);
                    }
                }
                else
                {
                    Console.WriteLine();
                    ConsoleColors.WriteColoredLine("Item not found.", ConsoleColor.Red);
                }
            }
            else
            {
                Console.WriteLine();
                ConsoleColors.WriteColoredLine("Invalid item ID.", ConsoleColor.Red);
            }
        }

        public void RemoveItem(int displayId)
        {
            if (displayId >= 1 && displayId <= items.Length)
            {
                if (items[displayId - 1] is not null)
                {
                    if (items[displayId - 1].Status == ItemStatus.Borrowed)
                    {
                        Console.WriteLine();
                        ConsoleColors.WriteColoredLine("Return the item before removing it.", ConsoleColor.Red);
                    }
                    else
                    {
                        Console.WriteLine();
                        items[displayId - 1] = null;
                        ConsoleColors.WriteColoredLine("Item removed successfully.", ConsoleColor.Green);
                    }
                }
                else
                {
                    Console.WriteLine();
                    ConsoleColors.WriteColoredLine("Item not found.", ConsoleColor.Red);
                }
            }
            else
            {
                Console.WriteLine();
                ConsoleColors.WriteColoredLine("Invalid item ID.", ConsoleColor.Red);
            }
        }

        public void DisplayAvailableItems()
        {
            if (CountTotalItems() == 0)
            {
                ConsoleColors.WriteColoredLine("The library is empty.", ConsoleColor.Red);
                return;
            }
            if (CountAvailableItems() == 0)
            {
                ConsoleColors.WriteColoredLine("No available items found.", ConsoleColor.Red);
                return;
            }
            foreach (LibraryItem item in items)
            {
                if (item is null)
                {
                    continue;
                }
                else if (item.Status == ItemStatus.Available)
                {
                    item.DisplayDetails();
                    Console.WriteLine();
                }
            }
        }

        public void DisplayStatistics()
        {
            int totalItems = CountTotalItems();
            int availableItems = CountAvailableItems();
            int borrowedItems = CountBorrowedItems();
            int totalBooks = 0;
            int totalMagazines = 0;
            foreach (LibraryItem item in items)
            {
                if (item is null)
                {
                    continue;
                }
                else
                {
                    if (item is Book)
                        totalBooks++;
                    else if (item is Magazine)
                        totalMagazines++;
                }
            }
            Console.WriteLine($"Total Items : {totalItems}");
            Console.WriteLine($"Total Books : {totalBooks}");
            Console.WriteLine($"Total Magazines : {totalMagazines}");
            Console.WriteLine($"Available Items : {availableItems}");
            Console.WriteLine($"Borrowed Items : {borrowedItems}");
        }

        public int CountTotalItems()
        {
            int total = 0;
            foreach (LibraryItem item in items)
            {
                if (item is not null)
                    total++;
            }
            return total;
        }

        public int CountAvailableItems()
        {
            int total = 0;
            foreach (LibraryItem item in items)
            {
                if (item is not null && item.Status == ItemStatus.Available)
                    total++;
            }
            return total;
        }

        public int CountBorrowedItems()
        {
            int total = 0;
            foreach (LibraryItem item in items)
            {
                if (item is not null && item.Status == ItemStatus.Borrowed)
                    total++;
            }
            return total;
        }

        //public void ConsoleColors.WriteColoredLine(string text, ConsoleColor color)
        //{
        //    Console.ForegroundColor = color;
        //    Console.WriteLine(text);
        //    Console.ResetColor();
        //}
    }
}
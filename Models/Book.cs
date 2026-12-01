namespace PersonalLibraryManagementSystem.Models
{
    public class Book : LibraryItem
    {
        public Book(int id, string title, string author, int pageCount) : base(id, title)
        {
            Author = author;
            PageCount = pageCount;
        }
        public string Author { get; }
        public int PageCount { get; }

        public override void DisplayDetails()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Book");
            Console.ResetColor();
            Console.WriteLine($"ID : {Id+1}");
            Console.WriteLine($"Title : {Title}");
            Console.WriteLine($"Author : {Author}");
            Console.WriteLine($"Page Count : {PageCount}");
            Console.WriteLine($"Status : {Status}");
        }
    }
}
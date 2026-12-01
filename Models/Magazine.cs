namespace PersonalLibraryManagementSystem.Models
{
    public class Magazine : LibraryItem
    {
        public Magazine(int id,string title,string publisher,int issueNumber) : base(id,title)
        {
            Publisher = publisher;
            IssueNumber = issueNumber;
        }

        public string Publisher { get;}
        public int IssueNumber { get;}
        public override void DisplayDetails()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Magazine");
            Console.ResetColor();
            Console.WriteLine($"ID : {Id+1}");
            Console.WriteLine($"Title : {Title}");
            Console.WriteLine($"Publisher : {Publisher}");
            Console.WriteLine($"Issue Number : {IssueNumber}");
            Console.WriteLine($"Status : {Status}");
        }
    }
}
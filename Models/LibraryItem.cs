namespace PersonalLibraryManagementSystem.Models
{
    public abstract class LibraryItem
    {
        protected LibraryItem(int id,string title)
        {
            Id = id;
            Title = title;
            Status = ItemStatus.Available;
        }
        public int Id { get; }
        public string Title { get; }
        public ItemStatus Status { get; internal set; }
        public abstract void DisplayDetails();
    }
}

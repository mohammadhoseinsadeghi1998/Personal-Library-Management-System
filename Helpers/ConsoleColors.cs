namespace PersonalLibraryManagementSystem.Helpers
{
    public static class ConsoleColors
    {
        public static void WriteColoredLine(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}

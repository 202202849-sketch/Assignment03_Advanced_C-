namespace Assignment03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("User-defined delegate");

            var books = new List<Book>()
{
    new Book("111", "C# Intro", new[] {"Ali"}, new DateTime(2020,1,1), 120),
            new Book("222", "Advanced C#", new[] {"Sara","Mona"}, new DateTime(2022,6,10), 250)
};
            LibraryEngine.BookFunctionDelegate del = BookFunctions.GetTitle;
            LibraryEngine.processBook1(books, del);

            Console.WriteLine(" BCL delegate");
            Func<Book, string> funcdel = BookFunctions.GetAuthors;
            LibraryEngine.ProcessBook2(books, funcdel);
            Console.WriteLine("\n Anonymous method (ISBN)");
            LibraryEngine.processBook3(books, delegate (Book b) { return b.ISBN; });
            Console.WriteLine("\nLambda expression (PublicationDate) ");
            LibraryEngine.processBook4(books, b => b.PublicationDate.ToShortDateString());







        }
    }
}

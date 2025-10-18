using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment03
{
    internal class BookFunctions
    {

        public static string GetTitle(Book b) => b.Title;
        public static string GetAuthors(Book b) => string.Join(", ", b.Authors);
        public static string GetPrice(Book b) => b.Price.ToString();
        public static string GetISBN(Book b) => b.ISBN;
        public static string GetPublicationDate(Book b) => b.PublicationDate.ToShortDateString();
    }
}

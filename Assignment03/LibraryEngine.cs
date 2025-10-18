using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment03
{
    internal class LibraryEngine
    {
        public delegate string BookFunctionDelegate(Book b);
        public static void processBook1(List<Book> bList, BookFunctionDelegate fPtr)
        {
            foreach (var b in bList)
            {
                Console.WriteLine(fPtr(b));

            }
        }
        public static void ProcessBook2(List<Book> bList, Func<Book, string> fPtr)
        {
            foreach (var b in bList)
            {
                Console.WriteLine(fPtr(b));
            }
        }
        public static void processBook3(List<Book> bList, BookFunctionDelegate fPtr)
        {
            foreach (var b in bList)
            {
                Console.WriteLine(fPtr(b));

            }
        }
        public static void processBook4(List<Book> bList, BookFunctionDelegate fPtr)
        {
            foreach (var b in bList)
            {
                Console.WriteLine(fPtr(b));

            }
        }
    }
}

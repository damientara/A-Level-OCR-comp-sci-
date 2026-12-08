using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_14
{
    internal class Program
    {
        public struct Book
        {
            public string Title;
            public double Price;
        }
        static void Main(string[] args)
        {//Task 14: TRY   Writing an Array of Records to a CSV File Using a Procedure

            //create an array of records with sample data
            Book[] books = new Book[]
            {
                new Book{Title="The Great Gatsby",Price=10.99},
                new Book{Title="1984",Price=8.50},
                new Book{Title="To Kill a Mockingbird",Price=12.30}
            };

            //Get full file path
            string path = getFullPath("books.csv");

            // TODO: Call a procedure to write the array of book records to the file
        }

        static string getFullPath(string fileName)
        {//function to get file name and path
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\" + fileName;
            return filePath;
        }

        // TODO: Create a procedure named WriteBooksToFile that takes the file path and an array of Book records as parameters.
        // TODO: Write each book's Title and Price to the file in CSV format.
    }
}

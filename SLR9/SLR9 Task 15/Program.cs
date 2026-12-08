using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_15
{
    internal class Program
    {
        public struct Book
        {
            public string Title;
            public double Price;
        }
        static void Main(string[] args)
        {//Task 15: TRY   Reading and Displaying Records from a CSV File Using a Function
            //create a list of records with sample data
            List<Book> books = new List<Book>();    
            //Get full file path
            string path = getFullPath("books.csv");

            // TODO: Call the ReadBooksFrom File function to read records from the file and store the returned list in books

            //output the contents of the list
            foreach (Book book in books)
            {
                Console.WriteLine(book.Title+"\t"+book.Price);
            }
        }
        static string getFullPath(string fileName)
        {//function to get file name and path
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\" + fileName;
            return filePath;
        }

        //TODO: Create a function named ReadBooksFromFile that takes the file path as a parameter and returns a list of Book records.
        //TODO: In the function read each line from the csv file, split each line into separate values, store the values in a record and add to the list.
    }
}

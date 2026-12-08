using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_9
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 9: TRY   Searching for a Word in a File

            string fileName = "words.txt";
            string filePath = getFullPath(fileName);

            Console.WriteLine("Enter a word to search for: ");
            string wordToSearch = Console.ReadLine();

            bool isFound = IsWordInFile(filePath, wordToSearch);
                
            Console.WriteLine("Word found: " + isFound);
        }

        static string getFullPath(string fileName)
        {
            //TODO: create a function that gets the directory and returns the full filepath
        }

        static bool IsWordInFile(string filePath, string wordToSearch)
        {//function that checks if a word exists in a file

            StreamReader reader = new StreamReader(filePath);           
            string line;
            while ((line = reader.ReadLine()) != null)
            {

                // TODO: check if line read in is equal to wordToSearch
                {
                    return true;
                }
            }          
            return false;
        }
    }
}

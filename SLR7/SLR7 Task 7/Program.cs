using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_7
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 7: TRY   String Manipulation with Lists

            //create a List containing ages of a group of people 
            List<string> books = new List<string> { "C# Basics", "Advanced C#", "Data Structures", "Algorithms" };

            // TODO: Find and print the index of "Data Structures" using the method .IndexOf
            int index = /*Type code here*/;
            Console.WriteLine("Index of 'Data Structures': " + /*Type code here*/);

            // TODO: Check if "C# Basics" is in the list using .Contains;
            // if so, modify it to C# Basics - Beginner Leveland print the new title
            if (/*Type code here*/)
            {
                int basicIndex = /*Type code here*/;
                books[basicIndex] /*Type code here*/;
                Console.WriteLine(/*Type code here*/);
            }

            // TODO: use a loop to print all book titles in uppercase

        }
    }
}

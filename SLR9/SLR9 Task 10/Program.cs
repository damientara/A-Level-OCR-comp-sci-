using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Get full file path
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\data.csv";

            //Get user to input their name and age
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();
            Console.Write("Enter your age: ");
            string age = Console.ReadLine();

            //Step 1: Use StreamWriter to open a file to append to
            StreamWriter writer = new StreamWriter(/*Type code here*/);

            //Step 2: Use .WriteLine to write name and age to file in CSV format (eg name,age)
            writer.WriteLine(/*Type code here*/);

            writer.Close();
            Console.WriteLine("Data written to file.");
        }
    }
}

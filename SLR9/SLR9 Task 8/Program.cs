using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_8
{
    internal class Program
    {//Task 8: TRY   Reading and Summing Numbers from a File

        static void Main(string[] args)
        {//main subroutines

            string fileName = "numbers.txt";
            string filePath = getFullPath(fileName);

            // TODO: Call the function to get the sum of numbers from the file
            int sum = SumNumbersFromFile(filePath);
            Console.WriteLine("Sum of numbers: " + sum);
        }

        static string getFullPath(string fileName)
        {//function to get file name and path
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\" + fileName;
            return filePath;
        }

        static int SumNumbersFromFile(string filePath)
        {
            // TODO: Create a function that reads numbers from a file and returns their sum
            int sum = 0;
            string line;
            StreamReader sr = new StreamReader(filePath);
            while ((line = sr.ReadLine()) !=null)
            {
                sum += int.Parse(line);
            }
            sr.Close();
            return sum;

        }


    }
}

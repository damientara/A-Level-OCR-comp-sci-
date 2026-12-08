using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_6
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 6: INVESTIGATE   Writing Array Values to a File
             
            //get file name and path
            //Step 1: Complete the following to get the full filepath for the text file output.txt
            string path = Directory.GetCurrentDirectory();
            string filepath = path + @"\data.txt";

            int[] numbers = { 10, 20, 30, 40, 50 };

            // Use StreamWriter to write array values to the file
            StreamWriter textFile = new StreamWriter(filepath);

            //Step 2: complete the following to iterate through the array
            foreach (int number in numbers)
            {//loop through array and write each value to file
                //Step 3: complete the following to write the current value to the file
                textFile.WriteLine(Convert.ToString(number), true);
            }

            textFile.Close(); //close file
            Console.WriteLine("Data written to " + filepath);
        }
    }
}

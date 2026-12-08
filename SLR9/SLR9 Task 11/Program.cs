using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_11
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 11: INVESTIGATE   Reading a Collection of Values from a CSV File and Displaying Them 

            //Get full file path
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\data.csv";

            //Check if file exists
            if (File.Exists(filePath))
            {
                StreamReader reader = new StreamReader(filePath);
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Split(',');//split string into separate values
                    //Complete the following to output the contents of the array values separated by a tab (\t)
                    Console.WriteLine(/*Type code here*/);
                }
                reader.Close();
            }
            else
            {
                Console.WriteLine("File not found.");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SLR9_Task_12
{
    internal class Program
    {
        public struct Person
        {
            public string Name;
            public int Age;
        }
        static void Main(string[] args)
        {//Task 12: INVESTIGATE   Writing an Array of Record Values to a CSV File 

            //create an array of records with sample data
            Person[] people = new Person[]
            {
                new Person{Name="John",Age=25},
                new Person{Name="Alice",Age=30},
                new Person{Name="Bob",Age=22}
            };

            //Get full file path
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\people.csv";

            //open file to write to
            StreamWriter writer = new StreamWriter(filePath);

            //Step 1: Complete the following to iterate through the people array
            foreach (/*Type code here*/)
            {
                //Step 2: Complete the following to write each persons name and age to the CSV file in the format (name,age)
                writer.WriteLine(/*Type code here*/);
            }

            writer.Close();
            Console.WriteLine("Array written to CSV file.");
        }
    }
}

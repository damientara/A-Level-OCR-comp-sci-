using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_13
{
    internal class Program
    {
        public struct Person
        {
            public string Name;
            public int Age;
        }
        static void Main(string[] args)
        {//Task 13: INVESTIGATE Reading Values from a CSV File into a List of Records 

            //create an empty list of records 
            List<Person> people = new List<Person>();

            //Get full file path
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\people.csv";

            //Step 1: Complete to check if the file exists
            if (/*Type code here*/)
            {
                StreamReader reader = new StreamReader(filePath);
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    //Step 2: complete the following to split the line read from file and store in the array values
                    string[] values = /*Type code here*/;
                    //Step 3: complete the following to store the values in a new record and add to the list
                    people.Add(new Person {Name = /*Type code here*/ ,Age = /*Type code here*/});
                }
                reader.Close();
            }
            else
            {
                Console.WriteLine("File not found.");
            }
            //iterate through the people list and output the details
            foreach (Person person in people)
            {
                Console.WriteLine(person.Name + "\t" + person.Age);
            }
        }
    }
}

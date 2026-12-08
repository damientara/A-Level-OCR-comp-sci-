using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWK_CH1_Cookie_Problem
{
    internal class Program
    {//Challenge 1: Cookie Problem (*)

        static void Main(string[] args)
        {
            string filename = getFileName();
            string Style = ReadStyle(filename);
            Console.WriteLine("Currently using {0} theme.", Style);
            ChangeStyle(Style, filename);
        }
        static string getFileName()
        {//Function to identify the path and filename for the cookie file
            //ENTER CODE HERE
            return "null";
        }
        static string ReadStyle(string fileName)
        {// Function to read colour scheme from file
            //enter code here to read in the currnt style from a text file and return it.
            //ENTER CODE
            return "null";
        }
        // Subroutine to save character data to a file
        static void WriteStyle(string Style, string fileName)
        {
            //ENTER CODE HERE to write style chosen to text file.
        }
        // Function to change the theme
        static void ChangeStyle(string Style, string fileName)
        { // Change the style  here to the opposite of the current style and write to file

            //ENTER CODE HERE
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR9_Task_7
{
    internal class Program
    {//Task 7: TRY   Writing a List of Strings to a File

        static void Main(string[] args)
        {//main subroutines
            List<string> lines = new List<string> { "Line 1", "Line 2", "Line 3" };
            string fileName = "output.txt";
            string filePath = getFullPath(fileName);

            // TODO: Call the procedure to write the list to the file
            writeToFile(lines, filePath);
        }

        static string getFullPath(string fileName)
        {//function to get file name and path
            string path = Directory.GetCurrentDirectory();
            string filePath = path + @"\" + fileName;
            return filePath;
        }

        static void writeToFile(List<string> lines, string path)
        {
            //TODO: Use StreamWriter to write each string in the list to the file.
            StreamWriter sw = new StreamWriter(path, true);
            foreach (string line in lines)
            {
               sw.WriteLine(line);
            }
            sw.Close();
        }
    }
}

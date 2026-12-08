using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWK_CH2_Notebook_Revisited_Program
{
    internal class Program
    {//Challenge 2: Notebook Revisited Program (**)
        static void Main(string[] args)
        {
            //initialise array of strings to act as notebook
            string[] Notebook = new string[10];
            string choice = null;
            string fileName = getFileName();
            ReadNotebook(ref Notebook, fileName);
            //output the contents of the notebook
            for (int i = 0; i < Notebook.Length; i++)
            {
                Console.WriteLine("{0}: {1}", i, Notebook[i]);
            }
            //identify choice and complete action
            do
            {//repeatedly ask for choice until the user asks to save
                Console.WriteLine("Do you want to add another Note (A) or save to file (S)");
                choice = Console.ReadLine().ToUpper();
                if (choice == "A")
                {  //write a new note 
                    Console.WriteLine("Enter the note number: ");
                    int Index = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter the note: ");
                    string Note = Console.ReadLine();
                    Notebook[Index] = Note;
                }
                else
                {
                    WriteNotebook(Notebook, fileName);
                }
            } while (choice != "S");
        }
        static string getFileName()
        {//Function to identify the path and filename for the cookie file
         //ENTER CODE HERE
        }

        static void ReadNotebook(ref string[] notebook, string fileName)
        {// procedure to read notes from file and add to to array
         //ENTER CODE HERE
        }

        static void WriteNotebook(string[] notebook, string fileName)
        {//Procedure to write notes from array to file
         //ENTER CODE HERE
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWK_CH3_RPG_Inventory_problem_revisited
{
    internal class Program
    {
        static void Main(string[] args)
        {            
            //initialise a list of strings for the inventory
            List<string> Inventory = new List<string>();
            string filepath = getFileName();
            Inventory = ReadInventory(Inventory, filepath);
            string Action = "";
            while (Action != "exit")//infinite loop
            {
                //  choose action
                Console.Write("Enter action (pick/drop/pull/search/exit): ");
                Action = Console.ReadLine();
                if (Action == "pick")
                {
                    Pick(ref Inventory);
                }
                else if (Action == "drop")
                {
                    Drop(ref Inventory);
                }
                else if (Action == "search")
                {
                    Search(Inventory);
                }
                else if (Action == "pull")
                {
                    Pull(Inventory);
                }
            }

            WriteInventory(Inventory, filepath);
        }

        static string getFileName()
        {//Function to identify the path and filename for the notebook file
         //ENTER CODE HERE
        }

        static List<string> ReadInventory(List<string> newInventory, string fileName)
        {// procedure to notes from file and add to to array
         //ENTER CODE HERE;

        }

        static void WriteInventory(List<string> newInventory, string fileName)
        {//Procedure to write notebook entries to the file
         //ENTER CODE HERE
        }

        static void Pick(ref List<string> newInventory)
        {//add item to list
            string Item;
            Console.Write("What item? : ");
            Item = Console.ReadLine();
            newInventory.Add(Item);
            Console.WriteLine("Item added.");
        }

        static void Drop(ref List<string> newInventory)
        {//remove item from list
            string Item;
            Console.Write("What item? : ");
            Item = Console.ReadLine();
            // Check if item exists
            if (newInventory.Contains(Item))
            {
                newInventory.Remove(Item);
                Console.WriteLine("Item dropped.");
            }
            else
            { Console.WriteLine("You do not have this item."); }
        }

        static void Search(List<string> newInventory)
        {//search for inventory by listing all items in list
            Console.WriteLine("Inventory:");
            foreach (string invItem in newInventory)
            {
                Console.WriteLine(invItem);
            }
        }

        static void Pull(List<string> newInventory)
        {
            string Item;
            Random RItem = new Random();
            Item = newInventory[RItem.Next(0, newInventory.Count + 1)];
            Console.WriteLine(Item);
        }
    }
}

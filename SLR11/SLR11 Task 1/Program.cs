using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR11_Task_1
{
    internal class Program
    {
        static int findValue(int[] listItems, int searchValue)
        {
            int index = -1;
            int current = 0;
            bool found = false;
            while (current < listItems.Length && found == false)
            {
                if (listItems[current] == searchValue)
                {
                    index = current;
                    found = true;
                }
                else
                {
                     current++;
                }
            }
            // Change this line of code so it is returning the position of the item searched
            return current;
        }
        static void Main(string[] args)
        {
            int[] items = new int[] { 6, 2, 14, 7, 18, 3 };
            Console.Write("Enter the value you want find: ");
            int value = Convert.ToInt32(Console.ReadLine());
            int position = findValue(items, value);
            if (position >= 0)
            {
                Console.WriteLine("The value you entered: {0} can be found in the array at position {1}", value, position);
            }
            else
            {
                Console.WriteLine("The value you entered: {0} is not in the array", value);
            }
        }

    }
}

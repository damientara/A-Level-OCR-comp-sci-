using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR11_Task_5
{
    internal class Program
    {
        static int findValue(int[] listItems, int searchValue)
        {
            // ENTER YOUR CODE HERE
        }

        static void Main(string[] args)
        {
            int[] items = new int[] { 2, 3, 6, 7, 14, 18 };
            Console.Write("Enter the value you want find: ");
            int value = Convert.ToInt32(Console.ReadLine());
            int position = findValue(items, value);

            Console.WriteLine("The value you entered: {0} can be found in the array at position {1}", value, position);
        }
    }
}

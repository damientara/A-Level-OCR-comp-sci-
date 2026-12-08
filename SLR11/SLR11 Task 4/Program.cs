using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR11_Task_4
{
    internal class Program
    {
        static int findValue(int[] listItems, int searchValue)
        {
            // ENTER YOUR CODE HERE
        }

        static int missingNumber(int[] listItems)
        {

            // ENTER YOUR CODE HERE

            return -1;
        }


        static void Main(string[] args)
        {
            int[] items = new int[] { 3, 0, 1 }; // Change the items in the array to try out different input
            int missing = missingNumber(items);

            if (missing >= 0)
            {
                Console.WriteLine("The missing number in the array is {0}", missing);
            }
            else
            {
                Console.WriteLine("Cannot find the missing number {0} in the array", missing);
            }

            Console.ReadLine();
        }

    }
}

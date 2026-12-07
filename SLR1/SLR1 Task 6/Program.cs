using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR1_Task_6
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 6: Investigate Increment and Decrement Operators
         //Replace each commented calculation with the alternative increment (++) or decrement (--) operators

            int y = 10;

            // 1. Increment y by 1 using the increment operator
            y++;
            Console.WriteLine("Value after increment: " + y);

            // 2. Decrement y by 1 using the decrement operator
            y--;
            Console.WriteLine("Value after decrement: " + y);
        }
    }
}

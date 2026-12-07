using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR1_Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 5: Investigate Compund Assignment Operators
         //Replace each commented calculation with the appropriate compound assignment operator.
            int x = 15;

            // 1. Add 5 to x using a compound assignment operator
            x += 5; 

            // 2. Subtract 3 from x using a compound assignment operator
            x -= 3; 

            // 3. Multiply x by 2 using a compound assignment operator
            x *= 2; 

            // 4. Divide x by 4 using a compound assignment operator
            x /= 4;   

            // 5. Find the remainder when x is divided by 2 using a compound assignment operator
            x %= 2;

            // Output the final value of x
            Console.WriteLine("Final value of x: " + x);
        }
    }
}

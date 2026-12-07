using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR1_Task_7
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 7: TRY Combined Operators 
            int a = 20;
            int b = 5;

            //Complete the code by performing each of the following steps 
            //using the appropriate operators.
            // 1. Increment a by 1
            a++;
            // 2. Multiply a by 3
            a *= 3;
            // 3. Add b to a using a compound assignment operator
            a += b;
            // 4. Divide a by 2
            a /= 2;
            // 5. Decrement b by 1 
            b--;
            // 6. Subtract b from a
            a -= b;

            // Output the final values of a and b
            Console.WriteLine("Final value of a: " + a);
            Console.WriteLine("Final value of b: " + b);
        }
    }
}

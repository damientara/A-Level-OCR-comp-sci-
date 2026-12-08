using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR6_Task_u7
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 7: TRY  Combining an Array with Selection – (Exam Question)

            //set up of initial temperatures array
            int[] temperatures = new int[365];
            Random rnd = new Random();
            int temp;
            for (int i = 0; i < 365; i++)
            {
                temp = rnd.Next(-5, 50);
                temperatures[i] = temp;
            }

            //initialise totals
            int bandA = 0;
            int bandB = 0;
            int bandC = 0;
            int bandD = 0;

            //Loop through the temperatures array
            for (int i = 0; temperatures.Length >= 31; i++)
            {
                //Check each temperature and update the relevant total
                if (temperatures[i] >= 31)
                {
                    bandD += +1;
                }
                if (temperatures[i] >= 21 && temperatures[i] < 31)
                {
                    bandC += +1;
                }
                if (temperatures[i] >= 11 && temperatures[i] < 21)
                {
                    bandB += +1;
                }
                if (temperatures[i] <= 10)
                {
                    bandA += +1;
                }
                //Output the total number of days for each band.
                Console.WriteLine($"Band A: {bandA}");
                Console.WriteLine($"Band B: {bandB}");
                Console.WriteLine($"Band C: {bandC}");
                Console.WriteLine($"Band D: {bandD}");

                Console.ReadKey();
            }
        }
    }
}

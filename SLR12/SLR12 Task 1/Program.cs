using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR12_Task_1
{
    internal class Program
    {

        static void displayValues(int[] itemList)
        {
            foreach (int value in itemList)
            {
                Console.Write("{0}, ", value);
            }
            Console.WriteLine();
        }

        static void sortItems(ref int[] itemList)
        {
            bool swapped = true;
            int temp = 0;
            int pass = 1;
            while (swapped == true && pass<= itemList.Length - 1)
            {
                swapped = false;
                for (int i = 0; i< itemList.Length - 2; i++)
                {
                    if (itemList[i] > itemList[i + 1])
                    {
                        temp = itemList[i];
                        itemList[i] = itemList[i + 1];
                        itemList[i + 1] = temp;
                        swapped = true;
                    }
                    i++;
                }   
            }
        }


        static void Main(string[] args)
        {
            int[] items = new int[] { 6, 2, 14, 7, 18, 3 };
            Console.Write("Unsorted Items :");
            displayValues(items);
            sortItems(ref items);
            Console.Write("Sorted Items :");
            displayValues(items);
        }


    }
}

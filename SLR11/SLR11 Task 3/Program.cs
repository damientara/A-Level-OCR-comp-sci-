using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR11_Task_3
{
      public class Program
    {
        private const int VALUE_NOT_FOUND = -1;

        public static void Main(string[] args) {
            int x = 4;
            int[] searchList = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine("LINEAR: " + linearSearch(searchList, x));
            Console.WriteLine("BINARY: " + binarySearch(searchList, x));
            Console.ReadKey(); // holds the output on the screen
        }

        private static int binarySearch(int[] searchList, int searchVal) {
            int start = 0;
            int end = searchList.Length - 1;
            int mid;

            while (start <= end) {
                mid = (start + end) / 2;

                if (searchList[mid] == searchVal) {
                    return mid;
                }
                else if (searchList[mid] < searchVal) {
                    start = mid+1;
                }
                else {
                    end = mid-1;
                }
            }
            Console.WriteLine("Value not found!");
            return VALUE_NOT_FOUND;
        }

        private static int linearSearch(int[] searchList, int searchVal) {
            for(int i=0; i<searchList.Length; i++) {
                if (searchList[i] == searchVal) {
                    return i;
                }
            }
            Console.WriteLine("Value not found!");
            return VALUE_NOT_FOUND;
        }

    }
}

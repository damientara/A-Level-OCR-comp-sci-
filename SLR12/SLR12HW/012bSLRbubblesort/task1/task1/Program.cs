using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
        static string getpath()
        {
            string path = Directory.GetCurrentDirectory();
            string filepath = path + @"\RouteInfo(in).csv";
            return filepath;
        }
    }
}

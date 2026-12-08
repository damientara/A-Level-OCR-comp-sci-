using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {//Task 5: TRY   Check and Print List Details

            //create a populated list of exam scores
            List<int> scores = new List<int> { 60, 75, 90, 82 };

            // TODO: Use a while loop to check if any score is below 70 and print a message if so
            bool improvementNeeded = false;
            int index = 0;
            while (!improvementNeeded && index < scores.Count)
            {//check each value in the list to see if they are below 70
                for (int score =0; score < scores.Count; score++) 
                {if (scores[score] == index) 
                {
                //if they are then output the message "some students need improvement" and stop looping


            }

            // TODO: Use a loop to print each score with the format "Score: " + score


        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class Sudo
    {
        internal void findMax()
        {
            int[] arr = new int[8];
            Console.WriteLine("Give 8 numbers");

            //Take values in a loop

            for(int i=0; i<arr.Length; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            int x = int.MinValue;
            int y = int.MinValue;
            int z = int.MinValue;

            foreach (int i in arr)
            {
                if (i > x)
                {
                    z = y;
                    y = x;
                    x = i;
                }

                else if (i>y && i < x)
                {
                    z = y;
                    y = i;
                }
                else if (i>z && i<x && i < y)
                {
                    z = i;
                }

            }

            Console.WriteLine($"First max number is: {x}");
            Console.WriteLine($"Second max number is: {y}");
            Console.WriteLine($"Third max number is: {z}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class FindMaxAndNextMax
    {
        internal void findMax()
        {

            int[] arr = new int[5];
            Console.WriteLine("Enter the array elements");
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }


            int max1 = int.MinValue;
            int max2 = int.MinValue;

            foreach(int i in arr)
            {
                if (i > max1)
                {
                    max2 = max1;
                    max1 = i;
                }

                else if (i > max2 && i != max1) {

                    max2 = i;
                }

               
            }

            Console.WriteLine($"Max Number is: {max1}");
            Console.WriteLine($"Max Number is: {max2}");

        }
    }
}

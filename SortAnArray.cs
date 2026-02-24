using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace LearningProj
{
    internal class SortAnArray
    {
        internal void sortArray()
        {
            int[] arr = { 1, 36, 5, 45, 22, 79, 55 };

            //First, let's print straight array
            Console.WriteLine(string.Join(" ", arr));

            //Sort the array in Ascending Order and print
            bubbleSortAsc(arr);
            Console.WriteLine(string.Join(" ", arr));

            //Sort the array in Descending Order and print
            bubbleSortDec(arr);
            Console.WriteLine(string.Join(" ", arr));

        }

        private void bubbleSortAsc(int[] arr)
        {   
            int size = arr.Length;
            int temp = 0;

            for (int i=0; i<size-1; i++)
            {
                for(int j=0; j<size-1-i; j++)
                {
                    if (arr[j] > arr[j + 1]) //Key part
                    {
                        temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        private void bubbleSortDec(int[] arr)
        {
            int size = arr.Length;
            int temp = 0;

            for(int i=0; i<size-1; i++)
            {
                for(int j=0; j<size-1-i; j++)
                {
                    if (arr[j] < arr[j + 1]) //Key part
                    {
                        temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }
    }
}

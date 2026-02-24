using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class PrintDuplicates
    {
        internal void findDuplicate()
        {
            int[] arr = { 1, 2, 3, 4, 2, 7, 8, 8, 3, 9, 2 };

            //lets sort this array first

            Sort(arr);

            for (int i = 0; i < arr.Length; i++)
            {


                for (int j = i + 1; j < arr.Length; j++)
                {
                    if(i>0 && arr[i] == arr[i-1])
                        continue;

                    if (arr[i] == arr[j])
                    {
                        Console.WriteLine(arr[i]);
                        break;
                    }
                }
            }
        }

        //Private function to sort array using Bubble Sort
        private void Sort(int[] arr)
        {
            int size = arr.Length;
            int temp = 0;

            for (int i = 0; i < size - 1; i++)
            {
                for (int j = 0; j < size - 1 - i; j++)
                {
                    if (arr[j] > arr[j+1])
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

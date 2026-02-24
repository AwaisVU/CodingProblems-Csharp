using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class PrintUniqueElements
    {
        internal void printUnique()
        {
            int[] array = { 1, 5, 9, 5, 8, 7, 9, 6 };

            for (int i = 0; i < array.Length; i++)
            {
                bool isUnique = true;

                for(int j=0; j<array.Length; j++)
                {
                    if ( i!=j && array[i] == array[j])
                    {
                        isUnique = false;
                        break;
                    }
                }
                if (isUnique)
                {
                    Console.Write(array[i]);
                }

            }
        }
    }
}

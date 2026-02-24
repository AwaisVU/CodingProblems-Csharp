using System;
using System.Collections.Generic;
using System.Text;

namespace LearningProj
{
    internal class Swap
    {
         internal void numSwap()
        {

            int nm1;
            int nm2;

            Console.WriteLine("Enter First Number");
            nm1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Second Number");
            nm2 = Convert.ToInt32(Console.ReadLine());

            (nm1, nm2) = (nm2, nm1);

            Console.WriteLine($"Swapped Nums are:{nm1} {nm2}");

            
        }
    }
}

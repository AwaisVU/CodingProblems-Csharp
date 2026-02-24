using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class EvenOrOdd
    {
        internal void checkEvenOdd()
        {
            Console.WriteLine("add a number");
            int num = Convert.ToInt32(Console.ReadLine());

            if (num % 2 == 0)
            {
                Console.WriteLine("It's an even number");
            }

            else
            {
                Console.WriteLine("It's an Odd number");
            }
        }
    }
}

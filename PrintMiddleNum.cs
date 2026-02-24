using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class PrintMiddleNum
    {
        //123
        internal void printMiddleValue()
        {
            Console.WriteLine("Enter three digits");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int num) && num < 000 && num > 999)
            {
                int trunc = num / 10;
                int disp = trunc % 10;
                Console.WriteLine(disp);
            }

            else { Console.WriteLine("Invalid Number"); }

        }
    }
}

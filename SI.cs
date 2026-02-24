using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class SI
    {
        //Calculate Simple Interest

        internal void simpInterest()
        {
            double inAmount;
            Console.WriteLine("Enter Initial Investment");
            inAmount = Convert.ToDouble(Console.ReadLine());

            double retAmount;
            Console.WriteLine("Enter Return Profit");
            retAmount = Convert.ToDouble(Console.ReadLine());

            double year;
            Console.WriteLine("Enter the year");
            year = Convert.ToDouble(Console.ReadLine());

            //Logic

            double simInt = inAmount * retAmount * year / 100;
            Console.WriteLine($"The simple Interest is {simInt}");

        }
            
    }
}

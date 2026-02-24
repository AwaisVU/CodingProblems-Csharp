using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class CompoundInterest
    {
        internal void CalculateCompoundInterest()
        {
            double Principal = ReadDouble("Enter principal investment");
            double Rate = ReadDouble("Enter the rate");
            double Time = ReadDouble("Enter tim in years");

            double final = CalCompInt(Principal, Rate, Time);
            Console.WriteLine($"The compound interest is: {final}");
        }

        ///Reusable Private Components

        private double CalCompInt(double prin, double rate, double time)
        {
            double amount = prin * Math.Pow((1 + rate / 100), time);
            return amount - prin;
        }
        
        private double ReadDouble(string message)
        {
            double value;
            Console.WriteLine(message);

            while(!double.TryParse(Console.ReadLine(), out value) || value < 0)
            {
                Console.WriteLine("Invalid input. Please enter a valid positive number: ");
            }
            return value;
        }
    }
}

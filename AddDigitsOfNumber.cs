using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{

    //A great example of using Modulus operator and while loop
    internal class AddDigitsOfNumber
    {
        internal void SumOfDigits()
        {
            string digits = "1589647";
            int newDigits = Convert.ToInt32(digits);
            int sum = 0;

            while (newDigits > 0) {
                int first = newDigits % 10; //7
                newDigits = newDigits / 10; //1589647
                sum = sum + first;

            }

            Console.WriteLine(sum);
        }
    }
}

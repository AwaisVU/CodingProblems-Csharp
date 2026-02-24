using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class PrintPrimeFindMax
    {
        //lets build private logic function first

        private bool isPrime(int num)
        {
            if(num < 1) {  return false; }

            for (int i = 2; i <= Math.Sqrt(num); i++) { 
            
                if(num%i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        //Actual Prog starts here

        internal void printPrime()
        {
            int[] arr = { 2, 5, 8, 9, 7, 11, 12, 15, 16 };
            int maxPrime = int.MinValue;

            foreach (int number in arr) {

                bool prime = isPrime(number);

                if (prime)
                {
                    Console.WriteLine($"The number {number} is a Prime number");

                    if (number > maxPrime)
                    {
                        maxPrime = number;
                    }
                }
            
            }

            Console.WriteLine($"The max prime number is {maxPrime}");

        }
    }
}

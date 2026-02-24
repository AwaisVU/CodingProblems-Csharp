using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
   public class ReverseNums
    {
        public static void ReverseNumbers()
        {
            Console.WriteLine("Enter first number");
            int nm1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter second number");
            int nm2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter third number");
            int nm3 = Convert.ToInt32(Console.ReadLine());

            (nm1, nm2, nm3) = (nm3, nm2, nm1);

            Console.WriteLine($"The reversed numbers are: {nm1} {nm2} {nm3}");
        }
            
    }
}

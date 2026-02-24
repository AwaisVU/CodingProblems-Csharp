using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class PrintTriangle
    {
        internal void printStar()
        {
            

            for (int rows = 1; rows <= 5; rows++) { 
                
                for (int space = 1; space <= 5-rows; space++)
                {
                    Console.Write(" ");
                }
                for (int star = 1; star <= 2 * rows - 1; star++) {

                    Console.Write("*");
                }

                Console.WriteLine();

            }
        }

        internal void printNums()
        {
            for (int row = 1; row <= 5; row++) {

                for (int sp = 1; sp < row; sp++) { 
                    
                    Console.Write(' ');
                
                }
                for (int num = 1; num <= 6-row; num++) { 
                
                    Console.Write(num);
                }

                Console.WriteLine();
            }
        }
    }
}

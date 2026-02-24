using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{

    //Let's practice Stack data structure here
    internal class DecimalToBinary
    {
        internal void convertDecToBin()
        {
            int num = 13;
            Stack<int> stack = new Stack<int>();
            

            while (num > 0)
            {
                int remainder = num % 2;
                stack.Push(remainder); //1>0>1>1
                num = num / 2;
            }
            while (stack.Count > 0)
            {
                Console.Write(stack.Pop());
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningProj
{
    internal class ReverseAnArray
    {
        internal void reverseArray()
        {
            int[] arr = { 1, 2, 3, 4, 5 };
            Stack<int> st = new Stack<int>();

            for (int i = 0; i < arr.Length; i++) {

                st.Push(arr[i]);
            }

            //Stack should always have an exlusive loop

            while (st.Count > 0) {

                Console.Write(st.Pop());
            }
        }
    }
}

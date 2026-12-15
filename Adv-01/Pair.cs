using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_01
{
    internal class Pair<T, U> 
       
    {
        public T First { get; set; }

        public U Second { get; set; }
        public Pair(T first, U second)
        {
            First = first;
            Second = second;
        }

        public void Print()
        {
            Console.WriteLine($"First :{First}");
            Console.WriteLine($"Second :{Second}");
        }

       

    }
}

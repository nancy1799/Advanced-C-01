using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_01
{
    internal class Factory<T> where T :Person, IPrintable, new()

    {
        public T Create()
        {
            return new T();
        }

        public void Print(T item)
        {
            item.Print();
            Console.WriteLine(item.Id);
        }
    }
}

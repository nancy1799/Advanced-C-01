using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_01
{
    internal interface IRepositry<T>
    {
        void Add(T item);
        T GetById(int id);
        void Delete(int id);
    }
}

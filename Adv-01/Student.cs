using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_01
{
    internal class Student : Person, IPrintable
    {

        public string Name { get; set; }

        public Student()
        {
            Console.WriteLine("Student Created");
        }

        public void Print()
        {
            Console.WriteLine($"Student Name: {Name}");

        }
    }
}

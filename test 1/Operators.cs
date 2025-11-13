using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test_1
{
    internal class Operators
    
    {
        public void Add(int a, int b)
        {
            Console.WriteLine("Add" + (a + b));
        }

        public void Subtract(int a, int b)
        {
            Console.WriteLine("Subtract" + (a - b));
        }

        public void Multiply(int a, int b)
        {
            Console.WriteLine("Multiply" + a * b);
        }

        public void Divide(int a, int b)
        {
            Console.WriteLine("Divide" + a / b);
        }

        public void OddEvenFinder(int number)
        {
            Console.WriteLine(number % 2 == 0 ? "EvenNumber" : "OddNumber");
        }

    }
}


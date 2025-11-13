using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    internal class ArraySum
    {
        public void CalculateArraySum()
        {
            int[] numbers = { 3, 7, 6, 9, 0 }; // example array
            int sum = 0;

            foreach (int num in numbers)
            {
                sum += num;
            }

            Console.WriteLine("The sum of all elements in an array = " + sum);
        }
    }
}

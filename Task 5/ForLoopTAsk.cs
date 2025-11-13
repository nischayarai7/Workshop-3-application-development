using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    internal class ForLoopTAsk
    {
        public void PerformForLoopTask()
        {
            Console.Write("Enter a Number(N): ");
            int n = Convert.ToInt32(Console.ReadLine());
            int sum = 0;
            for (int i =1; i<= n; i++)
            {
                sum += i;
            }

            Console.WriteLine($"The sum from 1 to {n} is: {sum}");
        }
    }
}

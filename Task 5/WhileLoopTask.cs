using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    internal class WhileLoopTask
    {
        public void PerformWhileLoopTask()
        {
            int i = 1;

            while (i <= 20)
            {
                if (i == 15)
                    break; // stop when number is 15

                if (i % 4 == 0)
                {
                    i++;
                    continue; // skip multiples of 4
                }

                Console.WriteLine(i);
                i++;
            }
        }
    }
}

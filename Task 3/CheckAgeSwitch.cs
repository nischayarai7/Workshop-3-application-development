using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3
{
    internal class CheckAgeSwitch
    {
        public void PerformCheckAgeSwitch()
        {

            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            switch (age)
            {
                case < 13:
                    Console.WriteLine("You are a Child.");
                    break;

                case >= 13 and <= 19:
                    Console.WriteLine("You are a Teenager.");
                    break;

                default:
                    Console.WriteLine("You are an Adult.");
                    break;
            }
        }
    }
}



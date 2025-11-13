using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_6
{
    internal class ExceptionHandeling
    {
        public void PerformExceptionHandeling()

        {
            try
            {
                Console.Write("Enter a number: ");
                string input = Console.ReadLine();

                int number = Convert.ToInt32(input);
                Console.WriteLine("You entered: " + number);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            finally
            {
                Console.WriteLine("Program Executed");
            }
        }

    }
}





using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_6
{
    internal class CheckPassword
    {
        public void ValidatePassword()
        {
            try
            {
            
            Console.Write("Enter Your Password: ");
            string password = Console.ReadLine();

            //checking password length

             if (password.Length < 6)
            {
                throw new  Exception ("Password must be atleast 6 character");
            }

                // If no exception, password is valid
                Console.WriteLine("Password satisfies the requirement.");
            }
          catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test_2
{
    internal class NullOperators
    {
        public void PerformNullCheck()
        {
            String username = null;

            // Using ternary operator
            Console.WriteLine(username == null? "username is not available" : username);

            // Using null-coalescing operator
            Console.WriteLine(username ?? "User name is not available");

            // Use the Null-Coalescing Assignment Operator (??=) to assign a value to username 
            username ??= "default_user";

            //print the updated value of username
            Console.WriteLine(username);
        }




    }
}

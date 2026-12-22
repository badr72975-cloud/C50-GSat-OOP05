using System;
using System.Collections.Generic;
using System.Text;

namespace Assiment__5_OOP
{
    static class DeliveryUtilities
    {
       public static void PrintSeparator()
        {
            Console.WriteLine("==========================================");

        }
        public static void PrintSystemTitle(string title = "Delivery Center")
        {
            PrintSeparator();
            Console.WriteLine(title);
            PrintSeparator();
        }
    }
}

using AssimentOOP2;
using System.Reflection.Metadata;

namespace Assiment__5_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //a) What happens when you assign one object variable to another object variable?
            //both refrence variable point to the same object at heap.

            //b) Does assigning one object to another create a new object? Explain.
            // No ,not create a new object the assigning do copy from reference 

            //c) What is the difference between copying an object and copying its reference?
            // copying an object => you create new object the same data
            //copying its reference => you point to the old object without create a new object
            #endregion

            #region Question2
            //a) What is a Shallow Copy?
            // create a new object and copy a value type field;
            //for reference type i create the ref only and both ref point to object

            //b) What is a Deep Copy?
            // create a new object and create a new reference for object
            // simply original and copy are independent

            //c) What happens to reference-type members when a Shallow Copy is created?
            // copy references not create two objects in the heap both ref point to the same object

            //d) What happens to reference-type members when a Deep Copy is created?
            // create a new ref point to a new object ,two copies independent

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            // when we have value type safe , ref contain the ref => class person ,class address
            //if icreate it do the problem because donot there independent copy 
            #endregion
            #region Question3
            //a) What is a static field, and how is it different from an instance field?
            // A static field belongs to the class itself (shared across all instances, one copy in memory),
            // whereas an instance field belongs to each individual object (each 'new' instance gets its own copy).

            //b) What is a static method? Can a static method directly access instance members?
            // A static method belongs to the class and can be called without an instance. No, it cannot directly access instance members (no 'this' reference).

            //c) What is a static constructor, and when is it executed?
            // A static constructor initializes static data; CLR runs it automatically once before the first use of the class.

            //d) What is a static class? Can you create an object from a static class?
            // A static class can only contain static members and cannot be instantiated (no 'new') or inherited.









            #endregion

            #region Question4
            //a) What is an Extension Method?
            //a) A static method that adds new functionality to an existing type without modifying 
            //it or using inheritance, called like an instance method.

            //b) What keyword must be used in the first parameter of an extension method?
            //The 'this' keyword.

            //c) Where must an extension method be declared?
            // Inside a non-nested static class.

            //d) Can an extension method access private members of the class it extends?
            // No, only accessible members (mainly public; internal if within the same assembly).



            #endregion
            #region Question5
            //a) What is a Partial Class?
            //claas i can part it of another file

            //b) Why would a developer split one class into multiple files?
            //Organize the code ,readable code , if i have generate class and i want change or
            //provide it i save my change if there update in generate class

            //c) What is a Partial Method?
            // method have signeture only and i complete it in another class

            //d) What happens if a declared partial method has no implementation?
            //d) No compiler error for a standard partial method (no explicit access modifier);
            // the compiler removes the declaration and its calls. (Explicitly public/extern/non-void declarations in modern C#
            // require an implementation.)
            #endregion


            #region practical
            Shipment shipment1 = new StandardShipment("SH1", "LAP", 5, 4, new DeliveryAddress("cairo", "TAHREER",15));
            Shipment shipment2 = shipment1;

            shipment2.Description = "computer";
            Console.WriteLine("====================Object copying===============");
            Console.WriteLine($" Original Shipment{shipment1.Description}");
            Console.WriteLine($" Assigned Shipment{shipment2.Description}");
            Console.WriteLine($"the Same object : {ReferenceEquals(shipment1.Description, shipment2.Description)}");
            Shipment shipment3 = shipment1.CopyShipment();
          
            shipment3.DeliveryFee = 15;
            Console.WriteLine("====================After change===============");

            Console.WriteLine(shipment1.DeliveryFee);
            Console.WriteLine(shipment3.DeliveryFee);

            Console.WriteLine("====================Shallow Copy===============");

            Shipment shipment4 = shipment1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address :{shipment1}");
            Console.WriteLine($"Oopied Shipment Address :{shipment4}");
            shipment4.Destination.City = "Alex";
            Console.WriteLine("====================Changing copied shipment address...===============");
            Console.WriteLine($"Original Shipment Address :{shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address :{shipment4.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object :{ReferenceEquals(shipment1.Destination.City, shipment4.Destination.City)}" );


            Console.WriteLine("====================Deep Copy===============");

            Shipment shipment5 = shipment1.DeepCopy();
            Console.WriteLine($"Original Shipment Address :{shipment1}");
            Console.WriteLine($"Oopied Shipment Address :{shipment5}");
            shipment5.Destination.City = "Giza";
            Console.WriteLine("====================Changing copied shipment address...===============");
            Console.WriteLine($"Original Shipment Address :{shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address :{shipment5.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object :{ReferenceEquals(shipment1.Destination.City, shipment5.Destination.City)}");
            Shipment shipment6 = new StandardShipment("SH4444441", "LAP", 5, 4, new DeliveryAddress("cairo", "TAHREER", 15));
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");


            shipment1.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine($"{shipment1.GetSummary()}");
            Console.WriteLine($"{shipment1.IsDelivered()}");



            DeliveryUtilities.PrintSystemTitle("Delivery Center");
            shipment1.UpdateTrackingStatus("Delivered");
            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine($"Is Delivered : {shipment1.IsDelivered()}"); 
            #endregion
        }
    }
}

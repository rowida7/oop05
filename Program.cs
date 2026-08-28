using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;

namespace oop05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions     
            //Q1 Object Copying
            //a) What happens when you assign one object variable to another object variable?
            // it copies the reference, so both references point to the same object

            //b) Does assigning one object to another create a new object? Explain.
            // No, it only copies the reference that point to the object

            //c) What is the difference between copying an object and copying its reference?
            // coping an object means creating a new one, however cpoying the reference only copy the address to the same object

            //Q2  Shallow Copy vs Deep Copy
            //a) What is a Shallow Copy?
            // create a new outer object (the refrence type members point to the same object)

            //b) What is a Deep Copy?
            // copy object data into totally new object with independent data

            //c) What happens to reference-type members when a Shallow Copy is created?
            // it's being shared between the objects

            //d) What happens to reference-type members when a Deep Copy is created?
            // create a new object of them so the copy have independent objects

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.


            //Q3 Static Members
            //a) What is a static field, and how is it different from an instance field ?
            // static field belongs to the class itself, instance filed it's owned to the object/instance itself
            // static members is being called by class name, instance field is being called by object name

            //b) What is a static method? Can a static method directly access instance members?
            // static method is shared to all class instanse, and it can't access the instance members

            //c) What is a static constructor, and when is it executed ?
            // it's a special type of constructor that CLR automatically call once per type before the first use of the class 
            // it's always private and doesn't take parameters 
            // it sets the static fileds to a default value

            //d) What is a static class? Can you create an object from a static class?
            //static class is a class that have only static members and can't be instantiated 


            //Q4 Extension Methods
            //a) What is an Extension Method?
            // it's a method that add methods/features to an existing type without editting the source

            //b) What keyword must be used in the first parameter of an extension method?
            // this

            //c) Where must an extension method be declared?
            // in a static class

            //d) Can an extension method access private members of the class it extends?
            // No it can't
            #endregion

            #region Main() Checklist
            // Create and use DeliveryUtilities.
            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            // Add and demonstrate the static shipment counter.
            // Demonstrate the static constructor.
            // Call GetTotalShipmentsCreated().
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryAddress address = new DeliveryAddress("Cairo", "El-Tahrir", 39);
            Shipment shipment = new Shipment("001", "Laptop", 200, 320, address);

            // Demonstrate reference assignment between two shipment variables.
            Shipment copy = shipment;
            // Demonstrate that reference assignment does not create a new object.
            Console.WriteLine($"is it the same object: {Object.ReferenceEquals(copy,shipment)}");

            // Create a Shallow Copy using MemberwiseClone().
            Shipment shallow = shipment.ShallowCopy();
            Console.WriteLine($"is it the same object: {Object.ReferenceEquals(shallow, shipment)}");
            // Demonstrate that the shallow copy shares the same DeliveryAddress.
            Console.WriteLine($"ShallowCopy DeliveryAddress: {Object.ReferenceEquals(shallow.Destination, shipment.Destination)}");
            
            // Create a Deep Copy.
            Shipment deep = shipment.DeepCopy();
            // Demonstrate that the deep copy has an independent DeliveryAddress.
            Console.WriteLine($"DeepCopy DeliveryAddress: {Object.ReferenceEquals(deep.Destination, shipment.Destination)}");

            deep.Destination.City = "Alex";
            Console.WriteLine(shipment.Destination.GetFullAddress());
            Console.WriteLine(deep.Destination.GetFullAddress());


            DeliveryUtilities.PrintSeparator();
            // Create and use ShipmentExtensions.
            // Demonstrate GetSummary().
            Console.WriteLine(shipment.GetSummary());

            // Demonstrate IsDelivered().
            Console.WriteLine(shipment.IsDelivered());
            #endregion

        }
    }
}

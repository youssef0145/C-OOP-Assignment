namespace C__OOP_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //1)
            //a) Method Overloading happens in the same class when you have multiple methods with the same name but different parameters (different number or types of parameters). Method Overriding happens between a parent class and a child class when the child class provides its own implementation of a method that already exists in the parent class with the exact same name and parameters, using virtual and override.
            //b) Static Binding (Early Binding) happens at compile time, where the compiler already knows which method to call, like in method overloading. Dynamic Binding (Late Binding) happens at runtime, where the program decides which overridden method to run based on the actual object type, not the reference type.
            //2)
            //a) The sealed keyword on a class prevents any other class from inheriting from it.
            //b) A sealed class cannot be inherited at all, while a sealed method is inside a normal class that can still be inherited, but child classes are not allowed to override that specific method anymore.
            //c) No, a sealed method cannot be overridden because marking it as sealed is specifically meant to stop any further derived classes from changing its implementation.
            #endregion


            #region Q3
            //Smart Delivery Management System..
            Console.WriteLine("Enter Delivery Center Name:");
            string centerName = Console.ReadLine()!;
            DeliveryCenter center = new DeliveryCenter(centerName);

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir", 10));
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Dokki", 5), 30);
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Main St", 12), "Germany", 100);

            Console.WriteLine();
            if (center.AddShipment(standard))
                Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(express))
                Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(international))
                Console.WriteLine("Shipment Added Successfully.");

            Console.WriteLine();
            center.PrintAllShipments();

            Console.WriteLine("Enter Tracking Code to Remove:");
            string removeCode = Console.ReadLine()!;
            bool removed = center.RemoveShipment(removeCode);
            Console.WriteLine(removed ? "\nShipment Removed Successfully.\n" : "\nShipment not found.\n");

            center.PrintAllShipments("Remaining Shipments");

            #endregion
        }
    }
}

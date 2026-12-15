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

            Driver driver = new Driver(101, "Ahmed Mohamed", "01012345678");
            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = driver;

            // d, e, f. Create Shipments
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir St", 10));

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Dokki St", 5), 30);

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Main St", 12), "Germany", 100);

            // g, h. Add and Print All Shipments
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            center.PrintAllShipments();

            // i. Printing Using DeliveryHelper
            Console.WriteLine("=======================================\n");
            Console.WriteLine("Printing Using DeliveryHelper...\n");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine();

            // j. Updating Weight (Method Overloading)
            Console.WriteLine("=======================================\n");
            Console.WriteLine("Updating Weight...\n");
            Console.WriteLine($"Original Weight : {standard.Weight} KG\n");

            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG\n");

            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG\n");

            // k. Printing Using Shipment[]
            Console.WriteLine("=======================================\n");
            Console.WriteLine("Printing Using Shipment[]...\n");
            Shipment[] mixedShipments = { standard, express, international };
            foreach (Shipment s in mixedShipments)
            {
                s.PrintShipment();
                Console.WriteLine();
            }
            Console.WriteLine("=======================================\n");

            // l. Sealed Class & Sealed Method Demo
            CompletedShipment completed = new CompletedShipment(
                "SH004", "Headphones", 1, 40, new DeliveryAddress("Alexandria", "Corniche Rd", 22));
            completed.PrintShipment();
            Console.WriteLine();

            PriorityInternationalShipment priorityIntl = new PriorityInternationalShipment(
                "SH005", "Medical Supplies", 4, 150, new DeliveryAddress("Paris", "Rue de Rivoli", 8), "France", 200);
            priorityIntl.GenerateCustomsReport();

            /*
             * Sealed Class (Compile-time Error if uncommented):
             * public class ArchivedShipment : CompletedShipment { }
             *
             * Sealed Method (Compile-time Error if uncommented):
             * public class UltraPriorityShipment : PriorityInternationalShipment
             * {
             *     public override void GenerateCustomsReport() { }
             * }
             */


        }

            #endregion
    }
    
}

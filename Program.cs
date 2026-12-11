namespace C__OOP_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //What is the difference between a class and a struct?
            ////A class is a reference type and gets stored in the heap, while a struct is a value type and is stored in the stack.
            ////When you copy a class object, both variables point to the same object in memory, so changing one affects the other.
            ////With a struct, it creates a completely separate copy of the data. Also, classes support inheritance and can take a null value, while structs cannot inherit from other classes or structs and cannot be null unless we make them nullable.

            // Why are classes more suitable than structs for large applications?
            ////Classes are better for large applications because big projects need OOP features like inheritance and polymorphism to organize and reuse code, which structs don't support.
            ////Also, passing large structs to methods copies all their data every time, which hurts performance and uses more memory, whereas classes only pass the reference. Finally,
            ////in big apps different parts of the code often need to share and update the same object, which is easy with classes.
            #endregion

            #region Q2
            // Which class is the parent class?
            ////Shipment
            //Which class is the child class?
            ////ExpressShipment
            // What members are inherited by ExpressShipment?
            ////ExpressShipment inherits the TrackingCode property from Shipment
            //Why is inheritance better than duplicating the same code in multiple classes?
            ////Inheritance is better than duplicating code because it lets you write the shared code once in the parent class and reuse it across all child classes. This makes the code cleaner, easier to maintain, and less likely to have bugs—if you need to change or fix something, you only update it in one place instead of editing every class
            #endregion


        }
    }
}

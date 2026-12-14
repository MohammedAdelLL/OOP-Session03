namespace OOP_Session03
{
    internal class Program
    {
        public static void ProcessPayment(PaymentMethod method, decimal amount)
        {
            if (method == null)
            {
                Console.WriteLine("Invalid payment method.");
                return;
            }

            bool success = method.Charge(amount);
            Console.WriteLine($"{method.GetType().Name} | Charge {amount}: {(success ? "Success" : "Failed")} | Remaining Balance: {method.Balance}");
        }

        static void Main(string[] args)
        {
            #region Q01 - Overloading, Overriding, and Binding
            /*
             a) Difference between Method Overloading and Method Overriding:
                - Method Overloading:
                  1. Multiple methods in the same class (or derived class) share the same name
                     but have different parameter lists (number, types, or order of parameters).
                  2. Return type alone cannot distinguish overloaded methods.
                  3. Resolved at compile time (Static / Early Binding).
                - Method Overriding:
                  1. A derived class provides a new implementation of a base class method
                     marked as virtual, abstract, or override, using the override keyword.
                  2. Must keep the exact same method signature (name, parameters, return type).
                  3. Resolved at runtime based on the actual object type (Dynamic / Late Binding).

             b) Difference between Static Binding and Dynamic Binding:
                - Static Binding (Early Binding):
                  The compiler resolves which method to call at compile time using the
                  declared reference type and argument types (used for non-virtual methods,
                  static methods, private methods, and method overloading).
                - Dynamic Binding (Late Binding):
                  The CLR resolves which method implementation to call at runtime based on
                  the actual runtime type of the object in memory, not the reference type
                  (used for virtual/override methods and interface implementations).
            */
            #endregion

            #region Q02 - Sealed Classes and Methods
            /*
             a) Purpose of the sealed keyword when applied to a class:
                It prevents any other class from inheriting from that class, protecting its
                behavior/invariants from modification through subclassing and enabling
                runtime devirtualization optimizations.

             b) Difference between a sealed class and a sealed method:
                - Sealed Class: Prevents the entire class from being inherited by any class
                  (e.g., public sealed class CompletedShipment : Shipment).
                - Sealed Method: Applied to an override method inside a non-sealed derived class
                  (e.g., public sealed override void GenerateCustomsReport()). The class itself
                  can still be inherited, but that specific method cannot be overridden further.

             c) Can a sealed method be overridden? Why?
                No. Marking an overridden method as sealed closes the override chain at that
                class level, so any further subclass trying to use override on that method
                causes a compile-time error.
            */
            #endregion

            #region Part 02 - Practical Checklist

            // a. Create a Driver.
            Driver driver = new Driver(101, "Ahmed Mohamed", "01012345678");

            // b. Create a DeliveryCenter.
            DeliveryCenter center = new DeliveryCenter("Delivery Center");

            // c. Assign the Driver to the DeliveryCenter (Aggregation).
            center.Driver = driver;

            // d. Create one StandardShipment.
            StandardShipment standardShipment = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80m,
                new DeliveryAddress("Cairo", "Tahrir Street", 15));

            // e. Create one ExpressShipment.
            ExpressShipment expressShipment = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60m,
                new DeliveryAddress("Giza", "Dokki Street", 8),
                30m);

            // f. Create one InternationalShipment.
            InternationalShipment internationalShipment = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120m,
                new DeliveryAddress("Berlin", "Alexanderplatz", 42),
                "Germany",
                100m);

            // g. Add all shipments to the DeliveryCenter.
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            // h. Print all shipments using PrintAllShipments() (Dynamic Binding).
            center.PrintAllShipments();

            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            Console.WriteLine();

            // j. Demonstrate both versions of UpdateWeight().
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("Updating Weight...");
            Console.WriteLine();
            Console.WriteLine($"Original Weight : {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5, 0.5);
            Console.WriteLine($"Updated Weight After Packing : {standardShipment.Weight} KG");
            Console.WriteLine();

            // k. Build a Shipment[] holding mixed types and print all of them in a loop.
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine();
            Shipment[] mixedShipments = new Shipment[]
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            foreach (Shipment shipment in mixedShipments)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }

            // l. Demonstrate the sealed class and sealed method.
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("Sealed Class & Sealed Method Demo...");
            Console.WriteLine();

            CompletedShipment completedShipment = new CompletedShipment(
                "SH004",
                "Books",
                4,
                50m,
                new DeliveryAddress("Alexandria", "Corniche Road", 20));
            completedShipment.PrintShipment();
            Console.WriteLine();
            // Attempting: public class ArchiveShipment : CompletedShipment { }
            // Compile-time error (CS0509): cannot derive from sealed type 'CompletedShipment'.

            PriorityInternationalShipment priorityShipment = new PriorityInternationalShipment(
                "SH005",
                "Medical Equipment",
                5,
                200m,
                new DeliveryAddress("London", "Baker Street", 221),
                "UK",
                150m);
            priorityShipment.PrintShipment();
            priorityShipment.GenerateCustomsReport();
            // Attempting inside a subclass of PriorityInternationalShipment:
            // public override void GenerateCustomsReport() { }
            // Compile-time error (CS0239): cannot override inherited member because it is sealed.

            Console.WriteLine("==========================================");

            #endregion
        }
    }
}

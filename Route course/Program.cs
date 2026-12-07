using System.ComponentModel;
using System.Globalization;
using System.Linq.Expressions;
using System.Numerics;
using System.Text;
using System.Timers;

namespace Route_course
{
    internal partial class Program
    {
        static void Main(string[] args)
        {

            #region Question1
            //a) What is Abstraction in Object-Oriented Programming?
            // Abstraction is the principle of hiding complex implementation details and exposing only the essential features and behaviors of an object focusing on what an object does rather than how it does it.

            //b) Why is abstraction considered one of the four pillars of OOP?
            //Because it reduces code complexity enforces a clear contract for derived classes and makes systems easier to maintain and extend without breaking existing code.
            #endregion

            #region Question2
            //a) What is the difference between an Abstract Class and an Interface?

            //Purpose: An abstract class represents an "is-a" relationship and shares common base code among closely related classes, whereas an interface represents a "can-do" contract/capability that any class can implement.
            //Members: An abstract class can contain fields, constructors, access modifiers, and both implemented and abstract methods; an interface only defines method/property signatures without instance fields or constructors.
            //Inheritance: A class can inherit from only one abstract class, while it can implement multiple interfaces.

            //b) When would you choose an Interface instead of an Abstract Class?
            // When you want to define a shared behavior across unrelated classes that do not share the same base hierarchy, or when a class needs to implement multiple contracts at the same time.

            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

            //Multiple Abstract Classes: No, C# supports single class inheritance only.
            //Multiple Interfaces: Yes, a class can implement multiple interfaces.
            #endregion

            #region Question3

            Driver driver = new Driver("Ahmed", "01012345678");

            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.AssignedDriver = driver;

            DeliveryAddress addr1 = new DeliveryAddress("Cairo", "Tahrir St", 10);
            DeliveryAddress addr2 = new DeliveryAddress("Giza", "Dokki St", 5);
            DeliveryAddress addr3 = new DeliveryAddress("Alex", "Smouha", 20);

            // a, b, c. Create shipments
            StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3, 80, addr1);
            ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr2, 30);
            InternationalShipment s3 = new InternationalShipment("SH003", "Television", 8, 120, addr3, "Germany", 100);

            // d. Add all shipments to the DeliveryCenter
            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);

            // e. Print all shipment details
            center.PrintAllShipments();

            // --- Assignment 04: Interfaces & Interface Polymorphism ---

            // f. Print the tracking status of every shipment
            Console.WriteLine("\nTracking Status");
            center.PrintTrackingStatuses();

            // g. Print the insurance cost of every shipment
            Console.WriteLine("\nInsurance");
            DeliveryReport.PrintInsurance(s1);
            DeliveryReport.PrintInsurance(s2);
            DeliveryReport.PrintInsurance(s3);

            // h. Store the shipment objects in an ITrackable[] array and print their tracking statuses
            Console.WriteLine("\n--- ITrackable[] Array ---");
            ITrackable[] trackables = new ITrackable[] { s1, s2, s3 };
            foreach (ITrackable t in trackables)
            {
                DeliveryReport.PrintShipment(t);
            }

            // i. Store the shipment objects in an IInsurable[] array and print their insurance values
            Console.WriteLine("\n--- IInsurable[] Array ---");
            IInsurable[] insurables = new IInsurable[] { s1, s2, s3 };
            foreach (IInsurable item in insurables)
            {
                DeliveryReport.PrintInsurance(item);
            }

            Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");

            // --- Existing Assignment 03 Functionality ---
            Console.WriteLine("\n--- Assignment 03 Checks ---");
            DeliveryHelper.PrintShipmentDetails(s1);
            DeliveryHelper.PrintShipmentDetails(s2);
            DeliveryHelper.PrintShipmentDetails(s3);

            s1.UpdateWeight(5);
            s2.UpdateWeight(4, 1.5m);

            Shipment[] mixedShipments = new Shipment[] { s1, s2, s3 };
            for (int i = 0; i < mixedShipments.Length; i++)
            {
                mixedShipments[i].PrintShipment();
            }

            CompletedShipment completed = new CompletedShipment("SH004", "Books", 2, 50, addr1);
            completed.PrintShipment();

            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Documents", 1, 150, addr3, "USA", 200);
            priority.GenerateCustomsReport();
            #endregion
        }
    }
}

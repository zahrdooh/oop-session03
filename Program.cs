using System.Numerics;
using System.Timers;
using System.Xml.Linq;

namespace oop_session03
{

    public struct DeliveryAddress
    {
        public string Street { get; set; }

        public string City { get; set; }

        public string Country { get; set; }


        public DeliveryAddress(
            string street,
            string city,
            string country)
        {
            Street = street;
            City = city;
            Country = country;
        }
    }
    public class Shipment
    {
        // Properties

        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get { return trackingCode; }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Invalid Tracking Code");

                trackingCode = value;
            }
        }


        public string Description
        {
            get { return description; }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Invalid Description");

                description = value;
            }
        }


        public decimal Weight
        {
            get { return weight; }

            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than 0");

                weight = value;
            }
        }


        public decimal DeliveryFee
        {
            get { return deliveryFee; }

            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid Delivery Fee");

                deliveryFee = value;
            }
        }


        public DeliveryAddress Destination { get; set; }


        // Constructor Overloading

        public Shipment()
            : this(
                "UNKNOWN",
                "No Description",
                1,
                0,
                new DeliveryAddress("Unknown", "Unknown", "Unknown"))
        {
        }


        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            TrackingCode = trackingCode;

            Description = description;

            Weight = weight;

            DeliveryFee = deliveryFee;

            Destination = destination;
        }


        // Virtual EstimatedCost Property

        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }


        // UpdateDeliveryFee

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }


        // Method Overloading - UpdateWeight

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }


        public void UpdateWeight(
            decimal newWeight,
            decimal extraPackingWeight)
        {
            if (newWeight <= 0 || extraPackingWeight < 0)
                throw new ArgumentException("Invalid Weight");

            Weight = newWeight + extraPackingWeight;
        }


        // Helper methods for printing

        protected void PrintCommonDetails()
        {
            Console.WriteLine("Tracking Code : " + TrackingCode);

            Console.WriteLine("Description   : " + Description);

            Console.WriteLine("Weight        : " + Weight + " KG");

            Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
        }


        protected void PrintEstimatedCost()
        {
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }


        // Virtual PrintShipment

        public virtual void PrintShipment()
        {
            PrintCommonDetails();

            PrintEstimatedCost();
        }
    }
    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)

            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
        }


        // Override PrintShipment

        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment");

            PrintCommonDetails();

            PrintEstimatedCost();
        }
    }
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;


        // ExtraFee Property

        public decimal ExtraFee
        {
            get { return extraFee; }

            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid Extra Fee");

                extraFee = value;
            }
        }


        // Override EstimatedCost

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }


        // Constructor

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)

            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            ExtraFee = extraFee;
        }


        // Override PrintShipment

        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");

            PrintCommonDetails();

            Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");

            PrintEstimatedCost();
        }
    }
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;

        private decimal customsFee;


        // DestinationCountry Property

        public string DestinationCountry
        {
            get { return destinationCountry; }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Invalid Country");

                destinationCountry = value;
            }
        }


        // CustomsFee Property

        public decimal CustomsFee
        {
            get { return customsFee; }

            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid Customs Fee");

                customsFee = value;
            }
        }


        // Override EstimatedCost

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }


        // Constructor

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)

            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            DestinationCountry = destinationCountry;

            CustomsFee = customsFee;
        }


        // Virtual GenerateCustomsReport

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report Generated.");
        }


        // Override PrintShipment

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");

            PrintCommonDetails();

            Console.WriteLine("Destination Country : " + DestinationCountry);

            Console.WriteLine("Customs Fee         : " + CustomsFee + " EGP");

            PrintEstimatedCost();
        }
    }

    public class Driver
    {
        public int DriverId { get; set; }

        public string FullName { get; set; }

        public string PhoneNumber { get; set; }


        public Driver(
            int driverId,
            string fullName,
            string phoneNumber)
        {
            DriverId = driverId;

            FullName = fullName;

            PhoneNumber = phoneNumber;
        }
    }
    public class DeliveryCenter
    {
        // Properties

        public string CenterName { get; set; }

        public Driver Driver { get; set; }


        // Private Shipment Array

        private Shipment[] shipments = new Shipment[20];

        private int count = 0;


        // Constructor

        public DeliveryCenter(string centerName)
        {
            if (string.IsNullOrWhiteSpace(centerName))
                throw new ArgumentException("Invalid Center Name");

            CenterName = centerName;
        }


        // Integer Indexer

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException();

                return shipments[index];
            }
        }


        // String Indexer

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }


        // AddShipment

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("Invalid Shipment.");
                return;
            }

            if (count >= 20)
            {
                Console.WriteLine("Delivery Center is Full.");
                return;
            }

            shipments[count] = shipment;

            count++;

            Console.WriteLine("Shipment Added Successfully.");
        }


        // RemoveShipment

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = null;

                    count--;

                    return true;
                }
            }

            return false;
        }


        // PrintAllShipments

        public void PrintAllShipments()
        {
            Console.WriteLine("\n====================================");

            Console.WriteLine("Delivery Center: " + CenterName);

            Console.WriteLine("====================================");

            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();

                Console.WriteLine("------------------------------------");
            }
        }
    }
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)

            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
        }


        public override void PrintShipment()
        {
            Console.WriteLine("\nCompleted Shipment");

            PrintCommonDetails();

            PrintEstimatedCost();
        }
    }
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)

            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination,
                destinationCountry,
                customsFee)
        {
        }


        // Sealed Override Method

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report Generated.");
        }


        // Override PrintShipment

        public override void PrintShipment()
        {
            Console.WriteLine("\nPriority International Shipment");

            PrintCommonDetails();

            Console.WriteLine("Destination Country : " + DestinationCountry);

            Console.WriteLine("Customs Fee         : " + CustomsFee + " EGP");

            PrintEstimatedCost();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // a. Create a Driver

            Driver driver = new Driver(
                1,
                "Ahmed Mohamed",
                "0123456789");


            // b. Create a DeliveryCenter

            DeliveryCenter center = new DeliveryCenter("Cairo Center");


            // c. Assign Driver to DeliveryCenter

            center.Driver = driver;

            Console.WriteLine("====================================");

            Console.WriteLine("Delivery Center");

            Console.WriteLine("====================================");

            Console.WriteLine("Driver: " + center.Driver.FullName);


            // Create Delivery Addresses

            DeliveryAddress address1 = new DeliveryAddress(
                "Street 1",
                "Cairo",
                "Egypt");

            DeliveryAddress address2 = new DeliveryAddress(
                "Street 2",
                "Cairo",
                "Egypt");

            DeliveryAddress address3 = new DeliveryAddress(
                "Street 3",
                "Berlin",
                "Germany");


            // d. Create StandardShipment

            StandardShipment s1 = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                address1);


            // e. Create ExpressShipment

            ExpressShipment s2 = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                address2,
                30);


            // f. Create InternationalShipment

            InternationalShipment s3 = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                address3,
                "Germany",
                100);


            // g. Add all shipments to DeliveryCenter

            center.AddShipment(s1);

            center.AddShipment(s2);

            center.AddShipment(s3);


            // h. Print all shipments

            Console.WriteLine("\nPrinting All Shipments...");

            center.PrintAllShipments();


            // i. DeliveryHelper

            Console.WriteLine("\nPrinting Using DeliveryHelper...");

            DeliveryHelper.PrintShipmentDetails(s1);

            DeliveryHelper.PrintShipmentDetails(s2);

            DeliveryHelper.PrintShipmentDetails(s3);


            // j. Demonstrate both UpdateWeight methods

            Console.WriteLine("\n====================================");

            Console.WriteLine("Updating Weight...");

            decimal originalWeight = s1.Weight;

            Console.WriteLine("Original Weight: " + originalWeight + " KG");


            // First Version

            s1.UpdateWeight(5);

            Console.WriteLine("Updated Weight: " + s1.Weight + " KG");


            // Second Version

            s1.UpdateWeight(5, 0.5m);

            Console.WriteLine(
                "Updated Weight After Packing: " + s1.Weight + " KG");


            // k. Shipment Array with Mixed Types

            Shipment[] allShipments = { s1, s2, s3 };

            Console.WriteLine("\n====================================");

            Console.WriteLine("Printing Using Shipment[]...");

            foreach (Shipment shipment in allShipments)
            {
                shipment.PrintShipment();
            }


            // l. Demonstrate Sealed Class

            CompletedShipment completedShipment =
                new CompletedShipment(
                    "SH004",
                    "Documents",
                    1,
                    20,
                    address1);

            Console.WriteLine("\n====================================");

            Console.WriteLine("Sealed Class Demonstration:");

            completedShipment.PrintShipment();


            // Demonstrate Sealed Method

            PriorityInternationalShipment priorityShipment =
                new PriorityInternationalShipment(
                    "SH005",
                    "Important Package",
                    4,
                    100,
                    address3,
                    "Germany",
                    50);

            Console.WriteLine("\n====================================");

            Console.WriteLine("Sealed Method Demonstration:");

            priorityShipment.GenerateCustomsReport();

            #region part1
            // q1 – Overloading, Overriding, and Binding
            //a) What is the difference between Method Overloading and Method Overriding?
            //-Overloading: Having multiple methods with the same name but different parameters in the same class.
            //- Overriding: A child class provides a new implementation of a virtual method inherited from the parent class.
            //b) What is the difference between Static Binding and Dynamic Binding?
            //- Static Binding: The method call is resolved at compile time.
            //- Dynamic Binding: The method call is resolved at runtime depending on the actual object type.
            //Q2 – Sealed Classes and Methods
            //a) What is the purpose of the sealed keyword when applied to a class?

            //It prevents other classes from inheriting from that class.

            //b) What is the difference between a sealed class and a sealed method?
            //- Sealed class: Cannot be inherited.
            //- Sealed method: Cannot be overridden by further derived classes.
            //c) Can a sealed method be overridden? Why?

            //No.Once a method is marked as sealed, further derived classes cannot override it.
            #endregion
        }
    }
}

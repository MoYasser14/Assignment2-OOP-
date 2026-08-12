using System;

namespace Assignment2_OOP_
{
    internal class Program
    {
        static void Main()
        {
            DeliveryCenter center = new DeliveryCenter();

            Console.Write("Enter Center Name: ");
            center.CenterName = Console.ReadLine();

            Console.WriteLine("===== Standard Shipment =====");

            Console.Write("Tracking Code: ");
            string tracking1 = Console.ReadLine();

            Console.Write("Description: ");
            string description1 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight1 = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee1 = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city1 = Console.ReadLine();

            Console.Write("Street: ");
            string street1 = Console.ReadLine();

            Console.Write("Building Number: ");
            int building1 = int.Parse(Console.ReadLine());

            DeliveryAddress address1 = new DeliveryAddress(city1, street1, building1);
            StandardShipment standard = new StandardShipment(tracking1, description1, weight1, fee1, address1);

            center.AddShipment(standard);

            Console.WriteLine("===== Express Shipment =====");

            Console.Write("Tracking Code: ");
            string tracking2 = Console.ReadLine();

            Console.Write("Description: ");
            string description2 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee2 = decimal.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city2 = Console.ReadLine();

            Console.Write("Street: ");
            string street2 = Console.ReadLine();

            Console.Write("Building Number: ");
            int building2 = int.Parse(Console.ReadLine());

            DeliveryAddress address2 = new DeliveryAddress(city2, street2, building2);
            ExpressShipment express = new ExpressShipment(tracking2, description2, weight2, fee2, address2, extraFee);

            center.AddShipment(express);

            Console.WriteLine("===== International Shipment =====");

            Console.Write("Tracking Code: ");
            string tracking3 = Console.ReadLine();

            Console.Write("Description: ");
            string description3 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee3 = decimal.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city3 = Console.ReadLine();

            Console.Write("Street: ");
            string street3 = Console.ReadLine();

            Console.Write("Building Number: ");
            int building3 = int.Parse(Console.ReadLine());

            DeliveryAddress address3 = new DeliveryAddress(city3, street3, building3);
            InternationalShipment international = new InternationalShipment(tracking3, description3, weight3, fee3, address3, country, customsFee);

            center.AddShipment(international);

            Console.WriteLine("=================================");
            Console.WriteLine($"Center Name: {center.CenterName}");
            Console.WriteLine("===== All Shipments =====");
            center.PrintAllShipments();

            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("===== Shipment Found =====");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("Enter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("===== Remaining Shipments =====");
            center.PrintAllShipments();
        }
    }
}
using OOP_02.Classes;
using OOP_02.Classes.Inheritance;
using OOP_02.Struct;
using System.ComponentModel.Design;

namespace OOP_02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question01
            /*
             a)class is refrence type and support inheritance | struct is avalue type and not support inheritance

            b)bec, classes are better  for complex data with behaviour inheritance and polymarphism

             */
            #endregion

            #region Question02
            /*
            a)Shipment
            b)ExpressShipment
            c)TrackingCode
            d)bec,it avoids code duplication and  improve codes reusability

             */
            #endregion


            //Get Center name from user
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.WriteLine("==========================================");
            while (true)
            {
                Console.Write("Enter Delivery Center Name: ");
                deliveryCenter.CenterName = Console.ReadLine();
                if (!string.IsNullOrEmpty(deliveryCenter.CenterName))
                    break;

            }
            Console.WriteLine("==========================================");


            string[] ShipmentTypes = { "Standard Shipment", "Express Shipment", "International Shipment" };

            for (int i = 0; i <3; i++)
            { 

                Console.WriteLine($"\n--- {ShipmentTypes[i]} ---\n");

                string trackCode;
                while (true)
                {
                    Console.Write("Tracking Code: ");
                    trackCode = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(trackCode))
                        break;
                    Console.WriteLine("Invalid Tracking Code !");
                }

                string description;
                while (true)
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(description))
                        break;
                    Console.WriteLine("Invalid Description");
                }

                double weight;
                while (true)
                {
                    Console.Write("Weight: ");
                    if (double.TryParse(Console.ReadLine(), out weight) && weight > 0)
                        break;
                    Console.WriteLine("Invalid Weight");
                }

                decimal deliveryFee;
                while (true)
                {
                    Console.Write("Delivery Fee: ");
                    if (decimal.TryParse(Console.ReadLine(), out deliveryFee) && deliveryFee > 0)
                        break;
                    Console.WriteLine("Invalid DeliveryFee");
                }

                string city;
                while (true)
                {
                    Console.Write("City: ");
                    city = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(city))
                        break;
                    Console.WriteLine("Invalid City");
                }

                string street;
                while (true)
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(street))
                        break;
                    Console.WriteLine("Invalid Street");
                }

                int buildNum;
                while (true)
                {
                    Console.Write("Building Number: ");
                    if (int.TryParse(Console.ReadLine(), out buildNum))
                        break;
                    Console.WriteLine("Invalid Building Number");
                }

                DeliveryAddress deliveryAddress = new DeliveryAddress(buildNum, street, city);

                if (i == 0)
                {
                    StandardShipment standard = new StandardShipment(trackCode, description, weight, deliveryFee, deliveryAddress);
                    deliveryCenter.AddShipment(standard);
                    Console.WriteLine("-----------------------------------------------------");
                }
                else if (i == 1)
                {
                    decimal extraFee;
                    while (true)
                    {
                        Console.Write("Extra Fee: ");
                        if (decimal.TryParse(Console.ReadLine(), out extraFee) && extraFee > 0)
                            break;
                        Console.WriteLine("Invalid ExtraFee");
                    }

                    ExpressShipment expressShipment = new ExpressShipment(trackCode, description, weight, deliveryFee, deliveryAddress, extraFee);
                    deliveryCenter.AddShipment(expressShipment);
                    Console.WriteLine("-----------------------------------------------------");

                }
                else
                {
                    string destinationCountry;
                    while (true)
                    {
                        Console.Write("Destination Country: ");
                        destinationCountry = Console.ReadLine()!;
                        if (!string.IsNullOrWhiteSpace(destinationCountry))
                            break;
                        Console.WriteLine("Invalid Destination Country");
                    }

                    decimal customFee;
                    while (true)
                    {
                        Console.Write("Custom Fee: ");
                        if (decimal.TryParse(Console.ReadLine(), out customFee) && customFee > 0)
                            break;
                        Console.WriteLine("Invalid CustomFee");
                    }

                    InternationalShipment international = new InternationalShipment(trackCode, description, weight, deliveryFee, deliveryAddress, destinationCountry,
                        customFee);
                    deliveryCenter.AddShipment(international);
                    Console.WriteLine("-----------------------------------------------------");

                }
            }

            #region Print All Shipments

            Console.WriteLine("\t __All Shipments__");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($" Shipment #{i + 1}\n");
                deliveryCenter[i].PrintShipment();
                Console.WriteLine("=======================================\n");
            } 
            #endregion


            #region Search Shipment
            string? trackingCode;
            while (true)
            {

                Console.Write("Enter Tracking Code to search: ");
                trackingCode = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(trackingCode))
                    break;
                else
                    Console.WriteLine("Empty Tracking Code!");
                Console.WriteLine("\n");
            }
            for (int i = 0; i < 3; i++)
            {
                if (trackingCode == deliveryCenter[i].TrackingCode)
                {
                    Console.WriteLine("--Shipment found--");
                    deliveryCenter[i].PrintShipment();
                }
            }
            #endregion

            Console.WriteLine("\n");

            #region Remove Shipment
            while (true)
            {
                Console.Write("Enter Tracking Code to Remove: ");
                trackingCode = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(trackingCode))
                    break;
                else
                    Console.WriteLine("Empty Tracking Code!");
            }
            deliveryCenter.RemoveShipment(trackingCode);
            Console.WriteLine("\n"); 
            #endregion


            //Remaining Shipment
            Console.WriteLine("============================================");
            Console.WriteLine("Remainig Shipments");
            Console.WriteLine("============================================");
            for (int i = 0; i < 2; i++)
            {
                if (deliveryCenter[i]!=null)
                    Console.WriteLine($"Tracking Code: {deliveryCenter[i].TrackingCode}");
            }

        }
    }
}

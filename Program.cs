using C_Assiginmnentoop1.Smart_Delivery_Management_System;

namespace C_Assiginmnentoop1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q.1.a
            // Delivery Address address1 = new DeliveryAddress();
            //address1.city="sohag";
            //DeliveryAddress address2 = address1;

            //address2.City = "Cairo";
            //address1 still="sohag"
            // address2 becomes "Cairo"  because stuct is value type
            // addess2.City = "Cairo";

            #endregion

            #region Q.1.b
            //Customer customer1 = new Customer();
            //customer1.Name = "Ahmed";

            //Customer customer2 = customer1;

            //customer2.Name = "Ali";

            //customer1.Name = "Ali" because class is reference type
            #endregion

            #region Q.2
            #region Q.2.a
            // There is no data protection because the fields are public and can be accessed and modified from anywhere in the program
            //There is no validation because the DeliveryFee can be negative, and there is no validation to prevent invalid values.
            //Any external code can change the value of DeliveryFee without any restrictions or validation.
            #endregion

            #region Q.2.b
            //We can improve the design by private fields and public prop to achive encapsulation
            #endregion

            #endregion

            #region DeliveryAddress
            //  DeliveryAddress address1 = new DeliveryAddress("Sohag", "Street 1", 123);
            //DeliveryAddress address2 = address1;
            //Console.WriteLine("----Befor chaing-----");
            //Console.WriteLine(address1.GetFullAddress());
            //Console.WriteLine(address2.GetFullAddress());
            // address2 = new DeliveryAddress("Cairo", "Street 2", 456);
            //Console.WriteLine("-------After chaing-----");
            //Console.WriteLine(address1.GetFullAddress());
            //Console.WriteLine(address2.GetFullAddress());


            #endregion

            //Shipment shipment1 = new Shipment("TRK123", "Electronics", 10.0m, 75.5m, address1);
            //shipment1.printShipmentDetails();





            // A) Create DeliveryCenter
            DeliveryCenter center = new DeliveryCenter(10);


            // B & C) Read and Add Three Shipments
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Data For Shipment {i + 1}");
                Console.WriteLine("-----------------------------");

                // Read Tracking Code
                string trackingCode;

                do
                {
                    Console.Write("Enter Tracking Code: ");
                    trackingCode = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(trackingCode))
                        Console.WriteLine("Tracking Code cannot be empty!");

                } while (string.IsNullOrWhiteSpace(trackingCode));


                // Read Description
                string description;

                do
                {
                    Console.Write("Enter Description: ");
                    description = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(description))
                        Console.WriteLine("Description cannot be empty!");

                } while (string.IsNullOrWhiteSpace(description));


                // Read Weight
                decimal weight;

                while (true)
                {
                    Console.Write("Enter Weight: ");

                    if (decimal.TryParse(Console.ReadLine(), out weight) && weight > 0)
                        break;

                    Console.WriteLine("Invalid Weight! Enter a positive number.");
                }


                // Read Delivery Fee
                decimal deliveryFee;

                while (true)
                {
                    Console.Write("Enter Delivery Fee: ");

                    if (decimal.TryParse(Console.ReadLine(), out deliveryFee) && deliveryFee > 0)
                        break;

                    Console.WriteLine("Invalid Delivery Fee! Enter a positive number.");
                }


                // Read City
                string city;

                do
                {
                    Console.Write("Enter City: ");
                    city = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(city))
                        Console.WriteLine("City cannot be empty!");

                } while (string.IsNullOrWhiteSpace(city));


                // Read Street
                string street;

                do
                {
                    Console.Write("Enter Street: ");
                    street = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(street))
                        Console.WriteLine("Street cannot be empty!");

                } while (string.IsNullOrWhiteSpace(street));


                // Read Building Number
                int buildingNumber;

                while (true)
                {
                    Console.Write("Enter Building Number: ");

                    if (int.TryParse(Console.ReadLine(), out buildingNumber) && buildingNumber > 0)
                        break;

                    Console.WriteLine("Invalid Building Number! Enter a positive integer.");
                }


                // Create DeliveryAddress
                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);


                // Create Shipment
                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );


                // Add Shipment To DeliveryCenter
                bool result = center.AddShipment(shipment);

                if (result)
                    Console.WriteLine("Shipment Added Successfully");
                else
                    Console.WriteLine("Delivery Center Is Full");

                Console.WriteLine("-----------------------------");
            }


            // D) Print Three Shipments Using Integer Indexer
            Console.WriteLine("\n========== All Shipments ==========");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nShipment Number {i + 1}");

                center[i].printShipmentDetails();

                Console.WriteLine("-----------------------------");
            }


            // E & F) Search Using String Indexer
            string searchCode;

            do
            {
                Console.Write("\nEnter Tracking Code To Search: ");
                searchCode = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(searchCode))
                    Console.WriteLine("Tracking Code cannot be empty!");

            } while (string.IsNullOrWhiteSpace(searchCode));


            Shipment foundShipment = center[searchCode];


            // G) Print Shipment If Found
            if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
            {
                Console.WriteLine("\n========== Shipment Found ==========");

                foundShipment.printShipmentDetails();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // H) Demonstrate DeliveryAddress Struct Copy Behavior
            Console.WriteLine("\n========== Struct Copy Demonstration ==========");

            DeliveryAddress address1 =
                new DeliveryAddress("Cairo", "Tahrir Street", 10);

            // Copy address1 into address2
            DeliveryAddress address2 = address1;

            // Modify address2
            address2.city = "Sohag";
            address2.street = "Naser Street";
            address2.number = 20;

            // Print Original Address
            Console.WriteLine("\nOriginal Address:");
            Console.WriteLine(address1.GetFullAddress());

            // Print Copied Address
            Console.WriteLine("\nCopied Address After Modification:");
            Console.WriteLine(address2.GetFullAddress());

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
         
    


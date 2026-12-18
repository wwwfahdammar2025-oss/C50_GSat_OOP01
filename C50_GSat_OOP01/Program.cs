using System.Globalization;

namespace C50_GSat_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Run();
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine();
                Console.WriteLine("Input ended unexpectedly. Exiting.");
                Environment.ExitCode = 1;
            }
        }

        static void Run()
        {
            // a) Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // b, c) Read data for three shipments and add each one to the center
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");
                Shipment shipment = ReadShipment();

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full. Shipment was not added.\n");
            }

            // d) Print the three shipments using the integer indexer
            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            // e) Ask the user to enter a tracking code
            Console.Write("Enter a tracking code to search: ");
            string trackingCode = (Console.ReadLine() ?? "").Trim();

            // f) Search for the shipment using the string indexer
            Shipment found = center[trackingCode];

            // g) Print the shipment if found; otherwise print "Shipment not found."
            // (a default shipment has no tracking code, which means "not found")
            if (!string.IsNullOrWhiteSpace(found.TrackingCode))
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
            else
                Console.WriteLine("Shipment not found.");

            // h) Demonstrate the DeliveryAddress struct copy behavior
            Console.WriteLine();
            DemonstrateStructCopy();
        }

        // Reads one shipment from the user
        static Shipment ReadShipment()
        {
            string trackingCode = ReadText("Tracking Code");
            string description = ReadText("Description");
            double weight = ReadPositiveDouble("Weight");
            decimal deliveryFee = ReadPositiveDecimal("Delivery Fee");
            string city = ReadText("City");
            string street = ReadText("Street");
            int buildingNumber = ReadPositiveInt("Building Number");

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
            return new Shipment(trackingCode, description, weight, deliveryFee, address);
        }

        // Proves that a struct is copied by value
        static void DemonstrateStructCopy()
        {
            Console.WriteLine("--- Struct Copy Test ---");

            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            // Copy the struct into a second variable, then modify ONLY the copy
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
        }

        // ---------- Input helpers: keep asking until the value is valid ----------

        static string ReadText(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string? input = Console.ReadLine();

                if (input is null)
                    throw new EndOfStreamException();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Value cannot be empty. Please try again.");
            }
        }

        static double ReadPositiveDouble(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string? input = Console.ReadLine();

                if (input is null)
                    throw new EndOfStreamException();

                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value > 0 && double.IsFinite(value))
                    return value;

                Console.WriteLine("Please enter a number greater than 0.");
            }
        }

        static decimal ReadPositiveDecimal(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string? input = Console.ReadLine();

                if (input is null)
                    throw new EndOfStreamException();

                if (decimal.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal value) && value > 0)
                    return value;

                Console.WriteLine("Please enter a number greater than 0.");
            }
        }

        static int ReadPositiveInt(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string? input = Console.ReadLine();

                if (input is null)
                    throw new EndOfStreamException();

                if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) && value > 0)
                    return value;

                Console.WriteLine("Please enter a whole number greater than 0.");
            }
        }
    }
}

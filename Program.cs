using System;

namespace Modul6
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                try
                {
                    var context = new TravelBookingContext();

                    Console.WriteLine("\nEnter travel details (or 'exit' to quit):");

                    Console.Write("Transport (plane/train/bus): ");
                    string? transportInput = Console.ReadLine();
                    if (IsExit(transportInput)) break;

                    Console.Write("Distance (km): ");
                    string? distanceInput = Console.ReadLine();
                    if (IsExit(distanceInput)) break;

                    Console.Write("Service Class (Economy/Business): ");
                    string? serviceClassInput = Console.ReadLine();
                    if (IsExit(serviceClassInput)) break;

                    Console.Write("Passengers: ");
                    string? passengersInput = Console.ReadLine();
                    if (IsExit(passengersInput)) break;

                    Console.Write("Child Discount (yes/no): ");
                    string? childDiscountInput = Console.ReadLine();
                    if (IsExit(childDiscountInput)) break;

                    Console.Write("Senior Discount (yes/no): ");
                    string? seniorDiscountInput = Console.ReadLine();
                    if (IsExit(seniorDiscountInput)) break;

                    Console.Write("Extra Baggage (yes/no): ");
                    string? extraBaggageInput = Console.ReadLine();
                    if (IsExit(extraBaggageInput)) break;

                    if (!double.TryParse(distanceInput, out double distance) || distance <= 0)
                    {
                        Console.WriteLine("Invalid distance value.");
                        continue;
                    }

                    if (!int.TryParse(passengersInput, out int passengers) || passengers <= 0)
                    {
                        Console.WriteLine("Invalid passengers value.");
                        continue;
                    }


                    if (!Enum.TryParse(serviceClassInput, true, out ServiceClass serviceClass))
                    {
                        Console.WriteLine("Invalid service class. Using Economy.");
                        serviceClass = ServiceClass.Economy;
                    }

                    var request = new TravelRequest
                    {
                        DistanceKm = distance,
                        ServiceClass = serviceClass,
                        Passengers = passengers,
                        HasChildDiscount = IsYes(childDiscountInput),
                        HasSeniorDiscount = IsYes(seniorDiscountInput),
                        ExtraBaggage = IsYes(extraBaggageInput)
                    };


                    switch (transportInput?.ToLower())
                    {
                        case "plane":
                            context.SetStrategy(new PlaneCostStrategy());
                            break;
                        case "train":
                            context.SetStrategy(new TrainCostStrategy());
                            break;
                        case "bus":
                            context.SetStrategy(new BusCostStrategy());
                            break;
                        default:
                            Console.WriteLine("Invalid transport type.");
                            continue;
                    }

                    decimal result = context.Calculate(request);

                    Console.WriteLine($"Total cost: {result:F2}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        static bool IsExit(string? input) =>
            input != null && input.Equals("exit", StringComparison.OrdinalIgnoreCase);

        static bool IsYes(string? input) =>
            input != null && input.Equals("yes", StringComparison.OrdinalIgnoreCase);
    }
}
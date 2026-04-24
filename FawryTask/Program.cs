using FawryTask.Enums;
using FawryTask.Factory;
using FawryTask.Models;

namespace FawryTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CarFactory factory = new CarFactory();
            Car? car = null;
            Console.WriteLine("================ Car ===================");
            while (true)
            {
                PrintMenu(car);
                var input = Console.ReadLine()?.Trim();

                Console.WriteLine(new string('─', 60));

                switch (input)
                {
                    case "1":
                        var engineType = ChooseEngineType();
                        if (engineType.HasValue)
                            car = factory.CreateCar(engineType.Value);
                        break;

                    case "2":
                        if (!EnsureCar(car)) break;
                        car!.Start();
                        break;

                    case "3":
                        if (!EnsureCar(car)) break;
                        car!.Accelerate();
                        break;

                    case "4":
                        if (!EnsureCar(car)) break;
                        car!.Brake();
                        break;

                    case "5":
                        if (!EnsureCar(car)) break;
                        car!.Stop();
                        break;

                    case "6":
                        if (!EnsureCar(car)) break;
                        var replacement = ChooseEngineType();
                        if (replacement.HasValue)
                            factory.ReplaceEngine(car!, replacement.Value);
                        break;

                    case "7":
                        if (!EnsureCar(car)) break;
                        Console.WriteLine($"\n  Status >> {car!.GetStatus()}\n");
                        break;

                    case "0":
                        Console.WriteLine("\n  Goodbye!\n");
                        return;

                    default:
                        Console.WriteLine("  Invalid option. Please try again.");
                        break;
                }

                Console.WriteLine(new string('─', 60));
            }
        }

        static void PrintMenu(Car? car)
        {
            Console.WriteLine("\n  ====== MENU ==========================");
            string carLabel = car is null ? "(no car yet)" : "Car ready";
            Console.WriteLine($"  [{carLabel}]");
            Console.WriteLine();
            Console.WriteLine("  [1]  Create new car");
            Console.WriteLine("  [2]  Start");
            Console.WriteLine("  [3]  Accelerate  (+20 km/h)");
            Console.WriteLine("  [4]  Brake       (-20 km/h)");
            Console.WriteLine("  [5]  Stop");
            Console.WriteLine("  [6]  Replace engine");
            Console.WriteLine("  [7]  Show status");
            Console.WriteLine("  [0]  Exit");
            Console.Write("\n  Your choice: ");
        }

        static EngineType? ChooseEngineType()
        {
            Console.WriteLine("\n  Choose engine type:");
            Console.WriteLine("    [1] Gas");
            Console.WriteLine("    [2] Electric");
            Console.WriteLine("    [3] Hybrid");
            Console.Write("\n  Engine: ");

            return Console.ReadLine()?.Trim() switch
            {
                "1" => EngineType.Gas,
                "2" => EngineType.Electric,
                "3" => EngineType.Hybrid,
                _ => PrintInvalidAndReturn()
            };

            static EngineType? PrintInvalidAndReturn()
            {
                Console.WriteLine("  Invalid engine choice.");
                return null;
            }
        }

        static bool EnsureCar(Car? car)
        {
            if (car is null)
            {
                Console.WriteLine("  No car exists yet. Create one first (option 1).");
                return false;
            }
            return true;
        }
    }
}

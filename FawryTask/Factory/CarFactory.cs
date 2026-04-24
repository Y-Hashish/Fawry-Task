using FawryTask.Engines;
using FawryTask.Enums;
using FawryTask.Models;

namespace FawryTask.Factory;

public class CarFactory
{
    public Car CreateCar(EngineType engineType)
    {
        Console.WriteLine($"\n[CarFactory] Building a new car with {engineType} engine...");
        IEngine engine = BuildEngine(engineType);
        return new Car(engine);
    }

    public void ReplaceEngine(Car car, EngineType engineType)
    {
        Console.WriteLine($"\n[CarFactory] Preparing replacement {engineType} engine...");
        IEngine engine = BuildEngine(engineType);
        car.ReplaceEngine(engine);
    }

    private static IEngine BuildEngine(EngineType engineType) => engineType switch
    {
        EngineType.Gas => new GasEngine(),
        EngineType.Electric => new ElectricEngine(),
        EngineType.Hybrid => new HybridEngine(),
        _ => throw new ArgumentOutOfRangeException(nameof(engineType), "Unknown engine type.")
    };
}

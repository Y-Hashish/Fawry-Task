namespace FawryTask.Engines;

public class HybridEngine : IEngine
{
    private readonly GasEngine _gasEngine = new();
    private readonly ElectricEngine _electricEngine = new();

    private IEngine _activeEngine;

    private const int ElectricThreshold = 50;

    public HybridEngine()
    {
        _activeEngine = _electricEngine;
    }

    public string EngineType => "Hybrid Engine";

    public int Speed => _activeEngine.Speed;

    public void IncreaseSpeed()
    {
        _activeEngine.IncreaseSpeed();
        Console.WriteLine($"  HybridEngine Active sub-engine: {_activeEngine.EngineType}");
    }

    public void DecreaseSpeed()
    {
        _activeEngine.DecreaseSpeed();
        Console.WriteLine($"  HybridEngine Active sub-engine: {_activeEngine.EngineType}");
    }

    public void OnCarSpeedChanged(int carSpeed)
    {
        IEngine nextEngine = carSpeed < ElectricThreshold ? _electricEngine : _gasEngine;

        if (nextEngine != _activeEngine)
        {
            Console.WriteLine($"  HybridEngine Speed {carSpeed} km/h → Switching from {_activeEngine.EngineType} to {nextEngine.EngineType}");

            _activeEngine.OnCarSpeedChanged(0);

            _activeEngine = nextEngine;
        }

        _activeEngine.OnCarSpeedChanged(carSpeed);
        Console.WriteLine($"  HybridEngine Active sub-engine: {_activeEngine.EngineType} | Speed: {_activeEngine.Speed} km/h");
    }

    public string GetStatus()
    {
        var active = _activeEngine == _electricEngine ? "Electric" : "Gas";
        return $"Hybrid Engine | Active: {active} | " +
               $"Electric Speed: {_electricEngine.Speed} km/h | " +
               $"Gas Speed: {_gasEngine.Speed} km/h";
    }
}

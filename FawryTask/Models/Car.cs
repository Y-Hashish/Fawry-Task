using FawryTask.Engines;

namespace FawryTask.Models;

public class Car
{
    private IEngine _engine;

    public int Speed { get; private set; }

    private const int SpeedStep     = 20;
    private const int MaxSpeed      = 200;
    private const int MinSpeed      = 0;

    private bool _isRunning = false;

    public Car(IEngine engine)
    {
        _engine = engine;
        Console.WriteLine($"[Car] Created with {_engine.EngineType}");
    }


    public void ReplaceEngine(IEngine newEngine)
    {
        if (_isRunning)
        {
            Console.WriteLine("[Car] ⚠  Cannot replace engine while the car is running. Stop the car first.");
            return;
        }

        Console.WriteLine($"[Car] Replacing {_engine.EngineType} → {newEngine.EngineType}");
        _engine = newEngine;
        Console.WriteLine($"[Car] Engine replaced successfully. New engine: {_engine.EngineType}");
    }


    public void Start()
    {
        if (_isRunning)
        {
            Console.WriteLine("[Car] Already running.");
            return;
        }

        _isRunning = true;
        Speed = 0;
        Console.WriteLine($"[Car] Started with {_engine.EngineType}. Speed: {Speed} km/h");
        NotifyEngine();
    }

    public void Stop()
    {
        if (!_isRunning)
        {
            Console.WriteLine("[Car] Already stopped.");
            return;
        }

        if (Speed != 0)
        {
            Console.WriteLine($"[Car] ⚠  Cannot stop — speed is {Speed} km/h. Brake to 0 first.");
            return;
        }

        _isRunning = false;
        Console.WriteLine($"[Car] Engine stopped.");
    }

    /// <summary>Increases speed by 20 km/h, up to 200 km/h.</summary>
    public void Accelerate()
    {
        if (!_isRunning)
        {
            Console.WriteLine("[Car] ⚠  Car is not running. Start the car first.");
            return;
        }

        if (Speed >= MaxSpeed)
        {
            Console.WriteLine($"[Car] Already at maximum speed ({MaxSpeed} km/h).");
            return;
        }

        Speed = Math.Min(Speed + SpeedStep, MaxSpeed);
        Console.WriteLine($"[Car] Accelerating → {Speed} km/h");
        NotifyEngine();
    }

    /// <summary>Decreases speed by 20 km/h, down to 0 km/h.</summary>
    public void Brake()
    {
        if (!_isRunning)
        {
            Console.WriteLine("[Car] ⚠  Car is not running.");
            return;
        }

        if (Speed == MinSpeed)
        {
            Console.WriteLine("[Car] Already at 0 km/h.");
            return;
        }

        Speed = Math.Max(Speed - SpeedStep, MinSpeed);
        Console.WriteLine($"[Car] Braking → {Speed} km/h");
        NotifyEngine();
    }

    // ─── Internal ──────────────────────────────────────────────────────────────

    private void NotifyEngine()
    {
        _engine.OnCarSpeedChanged(Speed);
    }

    // ─── Status ────────────────────────────────────────────────────────────────

    public string GetStatus()
    {
        var state = _isRunning ? "Running" : "Stopped";
        return $"Car Status  |  {state}  |  Car Speed: {Speed} km/h  |  {_engine.GetStatus()}";
    }
}

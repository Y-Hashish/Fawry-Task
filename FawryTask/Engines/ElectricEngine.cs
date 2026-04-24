namespace FawryTask.Engines;

public class ElectricEngine : IEngine
{
    public int Speed { get; private set; }

    public string EngineType { get; } = "Electric Engine";

    public void IncreaseSpeed()
    {
        Speed++;
        Console.WriteLine($"  ElectricEngine Internal speed increased to {Speed} km/h");
    }

    public void DecreaseSpeed()
    {
        if (Speed > 0)
        {
            Speed--;
            Console.WriteLine($"  ElectricEngine Internal speed decreased to {Speed} km/h");
        }
    }

    public void OnCarSpeedChanged(int carSpeed)
    {
        Speed = carSpeed;
        Console.WriteLine($"  ElectricEngine changed the car speed: {carSpeed} km/h => Engine speed becomes {Speed} km/h");
    }

    public string GetStatus() =>
        $"Electric Engine | Internal Speed: {Speed} km/h";
}

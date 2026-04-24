namespace FawryTask.Engines;

public class GasEngine : IEngine
{
    public string EngineType => "Gas Engine";
    public int Speed { get; private set; }

    public void IncreaseSpeed()
    {
        Speed++;
        Console.WriteLine($"  GasEngine Internal speed increased to {Speed} km/h");
    }

    public void DecreaseSpeed()
    {
        if (Speed > 0)
        {
            Speed--;
            Console.WriteLine($"  GasEngine Internal speed decreased to {Speed} km/h");
        }
    }

    public void OnCarSpeedChanged(int carSpeed)
    {
        Speed = carSpeed;
        Console.WriteLine($"  GasEngine changed the car speed: {carSpeed} km/h => Engine speed becomes {Speed} km/h");
    }

    public string GetStatus() =>
        $"Gas Engine | Internal Speed: {Speed} km/h";
}

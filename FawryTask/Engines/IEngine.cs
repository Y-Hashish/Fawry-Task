namespace FawryTask.Engines;

public interface IEngine
{
    string EngineType { get; }
    int Speed { get; }
    void IncreaseSpeed();
    void DecreaseSpeed();
    void OnCarSpeedChanged(int carSpeed);
    string GetStatus();
}

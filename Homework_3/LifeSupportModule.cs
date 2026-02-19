namespace homework3;

public class LifeSupportModule : StationModule
{
    private int _oxygenLevel;

    public LifeSupportModule(string name, int energyConsumption) : base(name, energyConsumption)
    {
        _oxygenLevel = 100;
    }

    public override void PerformDiagnostics()
    {
        Console.WriteLine($"Oxygen Level: {_oxygenLevel}%");
    }
}
namespace homework3;

public abstract class StationModule
{
    List<string> ResearchProjects;

    private int _energyConsumption;
    
    public string Name { get; }
    public bool IsRunning { get; set; }

    StationModule(string name, int energyConsumption)
    {
        Name = name;
        _energyConsumption = energyConsumption;
    }

    public abstract void PerformDiagnostics();

    public virtual void Start()
    {
        IsRunning = true;
    }
}
namespace homework3;

public class SolarPanel : IEnergySource
{
    private int _solarIntensity = 100;

    public double GetOutput()
    {
        return _solarIntensity * 100d;
    }    
}
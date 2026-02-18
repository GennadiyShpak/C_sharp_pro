namespace Homework;

public class SpaceShip
{
    private readonly int _fuel = 10000;
    private readonly List<CargoManifest> _cargoList = new();
    private readonly int _fuelConsumptionRate = 10;

    public string Name { get; }
    public Coordinates CurrentPosition { get;  set; }
    public double MaxCapacity { get; set; }

    public SpaceShip(string name, double maxCapacity)
    {
        Name = name;
        MaxCapacity = maxCapacity;
        CurrentPosition = new Coordinates(0, 0, 0);
    }

    public SpaceShip(string name) : this(name, 0)
    {
    }

    public void AddCargo(CargoManifest cargo)
    {
        if (cargo.Weight <= MaxCapacity)
        {
            _cargoList.Add(cargo);
        }
        else
        {
            Console.WriteLine($"Cargo {cargo.Name} exceeds the maximum capacity of the spaceship.");
        }
    }

    public void FlyTo(Coordinates newPosition)
    {
        var distance = CurrentPosition.GetDistance(newPosition);
        var fuelNeeded = distance * _fuelConsumptionRate;

        if (fuelNeeded > _fuel)
        {
            Console.WriteLine($"Not enough fuel to fly to the new position. Required more {fuelNeeded - _fuel} fuel units. Please help us");
        }

        CurrentPosition = newPosition;

        Console.WriteLine($"Spaceship {Name} flew to new position: ({CurrentPosition.X}, {CurrentPosition.Y}, {CurrentPosition.Z}).");
        Console.WriteLine("The ship has carried the following cargo:");
        foreach (var cargo in _cargoList)        {
            Console.WriteLine($"- {cargo.ToString()}");
        }
    }
}

using Homework;

var cargo1 = new CargoManifest("Cargo 1", 1000, "Category A");
var cargo2 = cargo1 with { Name = "Cargo 2" };

var newPosition = new Coordinates(10, 20, 30);

var spaceship = new SpaceShip("Apollo", 5000);

spaceship.AddCargo(cargo1);
spaceship.AddCargo(cargo2);

spaceship.FlyTo(newPosition);


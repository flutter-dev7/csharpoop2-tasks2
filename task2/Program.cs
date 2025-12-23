using task2;
using task2.Airplane;

Car car = new Car("Lexuc", 120, "Petrol", 4);
Airplane airplane = new Airplane("TJK", 900, "Air Fuel", 300);
Train train = new Train("TJK", 140, "Electric", 6);
System.Console.WriteLine("Car:");
car.PrintAutoInfo();
System.Console.WriteLine("Airplane:");
airplane.PrintAirplaneInfo();
System.Console.WriteLine("Train:");
train.PrintTrainInfo();
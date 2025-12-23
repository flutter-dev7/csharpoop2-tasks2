using hometask;

Computer computer = new Computer(16, 512, true);
computer.AddRam(16);
computer.AddStorage(512);
System.Console.WriteLine("Computer:");
System.Console.WriteLine($"RAM: {computer.Ram}GB");
System.Console.WriteLine($"Storage: {computer.Storage}GB");

Smartphone smartphone = new Smartphone(5, 8, 256);
smartphone.TakeSelfies();
smartphone.TakeSelfies();
System.Console.WriteLine("Smartphone:");
System.Console.WriteLine($"Number of selfies: {smartphone.NumberOfSelfies}");
System.Console.WriteLine($"RAM: {smartphone.Ram}GB");
System.Console.WriteLine($"Storage: {smartphone.Storage}GB");

Laptop laptop = new Laptop(5, 16, 512);
System.Console.WriteLine("Laptop:");
System.Console.WriteLine($"Weight: {laptop.Weight}");
System.Console.WriteLine($"Weight Check: {laptop.WeightCheck(4)}");
System.Console.WriteLine($"RAM: {laptop.Ram}GB");
System.Console.WriteLine($"Storage: {laptop.Storage}GB");

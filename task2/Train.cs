using System;

namespace task2;

public class Train : Transport
{
    public int Wagons { get; set; }
    public Train(string brand, int speed, string fuelType, int wagons) : base(brand, speed, fuelType)
    {
        Wagons = wagons;
    }
    public void PrintTrainInfo()
    {
        base.PrintInfo();
        System.Console.WriteLine($"Wagons: {Wagons}");
    }
}

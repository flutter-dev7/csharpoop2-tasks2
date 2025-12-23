using System;

namespace task2;

public class Car : Transport
{
    public int Wheels { get; set; }
    public Car(string brand, int speed, string fuelType, int wheels) : base(brand, speed, fuelType)
    {
        Wheels = wheels;
    }
    public void PrintAutoInfo()
    {
        base.PrintInfo();
        System.Console.WriteLine($"Wheels: {Wheels}");
    }
}

using System;

namespace task2.Airplane;
 
public class Airplane : Transport
{
    public int FlightRange { get; set; }
    public Airplane(string brand, int speed, string fuelType, int flightRange) : base(brand, speed, fuelType)
    {
        FlightRange = flightRange;
    }
    public void PrintAirplaneInfo()
    {
        base.PrintInfo();
        System.Console.WriteLine($"FlightRange: {FlightRange} km");
    }
}

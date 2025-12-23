public class Transport
{
    public string Brand { get; set; } = string.Empty;
    public int Speed { get; set; }
    public string FuelType { get; set; } = string.Empty;
    public Transport(string brand, int speed, string fuelType)
    {
        Brand = brand;
        Speed = speed;
        FuelType = fuelType;
    }
    public void PrintInfo()
    {
        System.Console.WriteLine($"Brand: {Brand}");
        System.Console.WriteLine($"Speed: {Speed} km/h");
        System.Console.WriteLine($"FuelType: {FuelType}");
    }
}
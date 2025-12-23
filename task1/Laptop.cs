using System;

namespace hometask;

public class Laptop : Computer
{
    public int Weight { get; set; }
    public Laptop(int weight, int ram, int storage) : base(ram, storage, true)
    {
        Weight = weight;
    }
    public bool WeightCheck(int weight)
    {
        if(Weight < weight) return true;
        else return false;
    }
}

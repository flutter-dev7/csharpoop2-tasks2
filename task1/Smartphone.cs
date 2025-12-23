using System;

namespace hometask;

public class Smartphone : Computer
{
    public int NumberOfSelfies { get; set; }
    public Smartphone(int numberOfSelfies, int ram, int storage) : base(ram, storage, false)
    {
        NumberOfSelfies = numberOfSelfies;
    }
    public void TakeSelfies()
    {
        NumberOfSelfies++;
    }
}

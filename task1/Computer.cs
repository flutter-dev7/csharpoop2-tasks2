using System;

namespace hometask;

public class Computer
{
    public int Ram { get; set; }
    public int Storage { get; set; }
    public bool Keyboard { get; set; } = false;
    public Computer(int ram, int storage, bool keyBoard)
    {
        Ram = ram;
        Storage = storage;
        Keyboard = keyBoard;
    }
    public void AddRam(int ram)
    {
        Ram += ram;
    }
    public void AddStorage(int storage)
    {
        Storage += storage;
    }
}

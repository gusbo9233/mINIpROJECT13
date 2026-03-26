using System;
using WeeklyMiniProject13;

public class Computer : Product
{
    public Computer(Price price, DateTime purchaseDate, string brand, string model, Office office)
        : base(price, purchaseDate, brand, model, office) { }
}

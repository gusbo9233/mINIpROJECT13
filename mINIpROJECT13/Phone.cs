using System;
using WeeklyMiniProject13;

public class Smartphone : Product
{
    public Smartphone(Price price, DateTime purchaseDate, string brand, string model, Office office)
        : base(price, purchaseDate, brand, model, office) { }
}

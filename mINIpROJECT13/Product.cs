using System;

namespace WeeklyMiniProject13
{
    public abstract class Product
    {
        public Price Price { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public Office Office { get; set; }
        public decimal PriceUsd { get; set; }

        public string ProductType => GetType().Name;

        public Product(Price price, DateTime purchaseDate, string brand, string model, Office office)
        {
            Price = price;
            PurchaseDate = purchaseDate;
            Brand = brand;
            Model = model;
            Office = office;
        }
    }
}

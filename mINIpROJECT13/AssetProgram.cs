using System;
using System.Collections.Generic;
using System.Globalization;

namespace WeeklyMiniProject13
{
    public class AssetProgram
    {
        private readonly EcbExchangeRateService _exchangeRateService = new(new HttpClient());
        private readonly List<Product> _assets = new();

        public async Task AddAsset(Product product)
        {
            var currencyCode = product.Price.Currency.ToString();
            product.PriceUsd = await _exchangeRateService.ConvertToUsdAsync(product.Price.Amount, currencyCode);
            _assets.Add(product);
        }

        public async Task Run()
        
        {
            var usa = new Office("USA", "USD");
            var sweden = new Office("Sweden", "SEK");
            var germany = new Office("Germany", "EUR");

            var tracker = this;

            await tracker.AddAsset(new Smartphone(new Price(200, Currency.USD), DateTime.Now.AddMonths(-36 + 4), "Motorola", "X3", usa));
            await tracker.AddAsset(new Smartphone(new Price(400, Currency.USD), DateTime.Now.AddMonths(-36 + 5), "Motorola", "X3", usa));
            await tracker.AddAsset(new Smartphone(new Price(400, Currency.USD), DateTime.Now.AddMonths(-36 + 10), "Motorola", "X2", usa));

            await tracker.AddAsset(new Smartphone(new Price(4500, Currency.SEK), DateTime.Now.AddMonths(-36 + 6), "Samsung", "Galaxy 10", sweden));
            await tracker.AddAsset(new Smartphone(new Price(4500, Currency.SEK), DateTime.Now.AddMonths(-36 + 7), "Samsung", "Galaxy 10", sweden));
            await tracker.AddAsset(new Smartphone(new Price(3000, Currency.SEK), DateTime.Now.AddMonths(-36 + 4), "Sony", "XPeria 7", sweden));
            await tracker.AddAsset(new Smartphone(new Price(3000, Currency.SEK), DateTime.Now.AddMonths(-36 + 5), "Sony", "XPeria 7", sweden));

            await tracker.AddAsset(new Smartphone(new Price(220, Currency.EUR), DateTime.Now.AddMonths(-36 + 12), "Siemens", "Brick", germany));

            await tracker.AddAsset(new Computer(new Price(100, Currency.USD), DateTime.Now.AddMonths(-38), "Dell", "Desktop 900", usa));
            await tracker.AddAsset(new Computer(new Price(100, Currency.USD), DateTime.Now.AddMonths(-37), "Dell", "Desktop 900", usa));
            await tracker.AddAsset(new Computer(new Price(300, Currency.USD), DateTime.Now.AddMonths(-36 + 1), "Lenovo", "X100", usa));
            await tracker.AddAsset(new Computer(new Price(300, Currency.USD), DateTime.Now.AddMonths(-36 + 4), "Lenovo", "X200", usa));
            await tracker.AddAsset(new Computer(new Price(500, Currency.USD), DateTime.Now.AddMonths(-36 + 9), "Lenovo", "X300", usa));

            await tracker.AddAsset(new Computer(new Price(1500, Currency.SEK), DateTime.Now.AddMonths(-36 + 7), "Dell", "Optiplex 100", sweden));
            await tracker.AddAsset(new Computer(new Price(1400, Currency.SEK), DateTime.Now.AddMonths(-36 + 8), "Dell", "Optiplex 200", sweden));
            await tracker.AddAsset(new Computer(new Price(1300, Currency.SEK), DateTime.Now.AddMonths(-36 + 9), "Dell", "Optiplex 300", sweden));

            await tracker.AddAsset(new Computer(new Price(1600, Currency.EUR), DateTime.Now.AddMonths(-36 + 14), "Asus", "ROG 600", germany));
            await tracker.AddAsset(new Computer(new Price(1200, Currency.EUR), DateTime.Now.AddMonths(-36 + 4), "Asus", "ROG 500", germany));
            await tracker.AddAsset(new Computer(new Price(1200, Currency.EUR), DateTime.Now.AddMonths(-36 + 3), "Asus", "ROG 500", germany));
            await tracker.AddAsset(new Computer(new Price(1300, Currency.EUR), DateTime.Now.AddMonths(-36 + 2), "Asus", "ROG 500", germany));
        }

        public void SortProducts()
        {
            Console.WriteLine(
                $"{"Office",-10}{"Asset",-15}{"Brand",-15}{"Model",-20}{"Price (USD)",15}{"Price (Local)",20}{"Purchase Date",15}");

            var grouped = _assets
                .GroupBy(p => p.Office.Name)
                .OrderBy(g => g.Key);

            foreach (var group in grouped)
            {
                var office = group.First().Office;
                var culture = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                    .FirstOrDefault(c => new RegionInfo(c.Name).ISOCurrencySymbol == office.CurrencyCode)
                    ?? CultureInfo.InvariantCulture;

                var sorted = group.OrderBy(p => p.PurchaseDate).ToList();

                foreach (var product in sorted)
                {
                    var daysUntilThreeYears = (product.PurchaseDate.AddYears(3) - DateTime.Now).TotalDays;

                    Console.ForegroundColor = daysUntilThreeYears switch
                    {
                        <= 90 => ConsoleColor.Red,
                        <= 180 => ConsoleColor.Yellow,
                        _ => ConsoleColor.White
                    };

                    Console.WriteLine(
                        $"{office.Name,-10}{product.ProductType,-15}{product.Brand,-15}{product.Model,-20}{product.PriceUsd,15:F2}{product.Price.Amount.ToString("C", culture),20}{product.PurchaseDate,15:yyyy-MM-dd}");
                }
            }

            Console.ResetColor();
        }
    }
}

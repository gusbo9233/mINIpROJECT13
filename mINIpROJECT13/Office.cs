using System;
using System.Collections.Generic;

namespace WeeklyMiniProject13
{
    public class Office
    {
        public string Name { get; set; }
        public string CurrencyCode { get; set; }

        public Office(string name, string currencyCode)
        {
            Name = name;
            CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        }
    }
}

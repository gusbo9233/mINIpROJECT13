using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace WeeklyMiniProject13
{
    public class EcbExchangeRateService
    {
        private const string FeedUrl = "https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml";
        private static readonly XNamespace Ns = "http://www.ecb.int/vocabulary/2002-08-01/eurofxref";

        private readonly HttpClient _http;
        private Dictionary<string, decimal>? _rates;

        public EcbExchangeRateService(HttpClient httpClient) => _http = httpClient;

        public async Task<decimal> ConvertFromUsdAsync(decimal usdAmount, string currencyCode)
        {
            var code = currencyCode.Trim().ToUpperInvariant();
            var rates = await GetRatesAsync();

            if (!rates.TryGetValue("USD", out var usdRate))
                throw new InvalidOperationException("USD rate missing from ECB feed.");

            if (code == "USD") return usdAmount;
            if (code == "EUR") return usdAmount / usdRate;

            if (!rates.TryGetValue(code, out var targetRate))
                throw new ArgumentException($"Currency '{code}' not found in the ECB feed.");

            return (usdAmount / usdRate) * targetRate;
        }

        public async Task<decimal> ConvertToUsdAsync(decimal localAmount, string currencyCode)
        {
            var code = currencyCode.Trim().ToUpperInvariant();
            var rates = await GetRatesAsync();

            if (!rates.TryGetValue("USD", out var usdRate))
                throw new InvalidOperationException("USD rate missing from ECB feed.");

            if (code == "USD") return localAmount;
            if (code == "EUR") return localAmount * usdRate;

            if (!rates.TryGetValue(code, out var targetRate))
                throw new ArgumentException($"Currency '{code}' not found in the ECB feed.");

            return (localAmount / targetRate) * usdRate;
        }

        public async Task<IReadOnlyDictionary<string, decimal>> ConvertFromUsdToAllAsync(decimal usdAmount)
        {
            var rates = await GetRatesAsync();

            if (!rates.TryGetValue("USD", out var usdRate))
                throw new InvalidOperationException("USD rate missing from ECB feed.");

            var eurAmount = usdAmount / usdRate;

            return rates
                .Where(r => r.Key != "USD")
                .ToDictionary(r => r.Key, r => eurAmount * r.Value, StringComparer.OrdinalIgnoreCase)
                .Concat([new KeyValuePair<string, decimal>("EUR", eurAmount)])
                .Concat([new KeyValuePair<string, decimal>("USD", usdAmount)])
                .ToDictionary(r => r.Key, r => r.Value, StringComparer.OrdinalIgnoreCase);
        }

        public void Refresh() => _rates = null;

        private async Task<Dictionary<string, decimal>> GetRatesAsync()
        {
            if (_rates is not null) return _rates;

            var xml = await _http.GetStringAsync(FeedUrl);
            var doc = XDocument.Parse(xml);

            _rates = doc
                .Descendants(Ns + "Cube")
                .Where(el => el.Attribute("currency") is not null)
                .ToDictionary(
                    el => el.Attribute("currency")!.Value,
                    el => decimal.Parse(el.Attribute("rate")!.Value, CultureInfo.InvariantCulture),
                    StringComparer.OrdinalIgnoreCase
                );

            return _rates;
        }
    }
}
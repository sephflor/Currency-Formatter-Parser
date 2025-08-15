using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Lab_30
{
    public class Money
    {
        public decimal Amount { get; private set; }
        public string CurrencyCode { get; private set; }

        public Money(string input)
        {
            Parse(input);
        }

        private void Parse(string input)
        {
            var cultures = new List<CultureInfo>
        {
            new CultureInfo("en-US"),
            new CultureInfo("fr-FR"),
            new CultureInfo("en-PH")
        };

            foreach (var culture in cultures)
            {
                if (decimal.TryParse(input, NumberStyles.Currency, culture, out decimal amount))
                {
                    Amount = amount;
                    CurrencyCode = GetCurrencyCode(culture);
                    return;
                }
            }

            throw new FormatException("Ambiguous format: " + input);
        }

        private string GetCurrencyCode(CultureInfo culture)
        {
            return new RegionInfo(culture.Name).ISOCurrencySymbol;
        }

        public override string ToString()
        {
            return $"{CurrencyCode} {Amount:F2}";
        }
    }

    public class Program
    {
        public static void Main()
        {
            var inputs = new List<string> { "$1,299.50", "1299,50", "PHP 1299.5" };
            var moneyList = new List<Money>();

            foreach (var input in inputs)
            {
                try
                {
                    moneyList.Add(new Money(input));
                }
                catch (FormatException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            var sortedMoneyList = moneyList.OrderBy(m => m.Amount).ToList();

            foreach (var money in sortedMoneyList)
            {
                Console.WriteLine(money);
            }

        }
    }
}
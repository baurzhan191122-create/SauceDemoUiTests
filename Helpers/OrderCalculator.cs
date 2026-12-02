using System.Globalization;

namespace SauceDemoUiTests.Helpers
{
    /// <summary>
    /// Тапсырыстың күтілетін сомаларын есептейді (Sauce Demo ережесі бойынша):
    ///   Item total = тауар бағаларының қосындысы,
    ///   Tax        = Item total × 8%, екі таңбаға дейін дөңгелектеледі,
    ///   Total      = Item total + Tax.
    /// UI тест сайттағы сомаларды осы класс есептеген мәндермен салыстырады,
    /// ал модульдік тесттер класты браузерсіз, жылдам тексереді.
    /// </summary>
    public static class OrderCalculator
    {
        /// <summary>Салық мөлшерлемесі — 8%.</summary>
        public const decimal TaxRate = 0.08m;

        /// <summary>Тауарлар бағасының қосындысы (Item total).</summary>
        public static decimal Subtotal(params decimal[] prices)
        {
            if (prices == null) throw new ArgumentNullException(nameof(prices));
            if (prices.Any(p => p < 0))
                throw new ArgumentOutOfRangeException(nameof(prices), "Баға теріс бола алмайды");
            return prices.Sum();
        }

        /// <summary>Салық: 8%, екі таңбаға дейін математикалық дөңгелектеу (0.005 → 0.01).</summary>
        public static decimal Tax(decimal subtotal)
        {
            if (subtotal < 0)
                throw new ArgumentOutOfRangeException(nameof(subtotal), "Сома теріс бола алмайды");

            return Math.Round(subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>Жалпы сома (Total) = Item total + Tax.</summary>
        public static decimal Total(params decimal[] prices)
        {
            var subtotal = Subtotal(prices);
            return subtotal + Tax(subtotal);
        }

        /// <summary>"$29.99" / "Item total: $39.98" → 29.99</summary>
        public static decimal ParseMoney(string label)
        {
            if (string.IsNullOrWhiteSpace(label)) throw new ArgumentException("Бос мәтін", nameof(label));
            var value = label.Substring(label.IndexOf('$') + 1).Trim();
            return decimal.Parse(value, CultureInfo.InvariantCulture);
        }
    }
}

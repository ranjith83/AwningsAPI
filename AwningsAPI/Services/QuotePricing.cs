using System.Text.RegularExpressions;

namespace AwningsAPI.Services
{
    /// <summary>
    /// Delivery fee rules shared by quotes and invoices.
    /// The fee is saved as a "Delivery Fee" line with the other items, so totals are worked
    /// out exactly as before. The screens leave that line out of the item list and show it
    /// under the totals with a checkbox, which arrives here as IncludeDeliveryFee.
    /// The frontend uses the same figure (QUOTE_DELIVERY_FEE in quote.constants.ts): keep
    /// the two in step.
    /// </summary>
    public static class QuotePricing
    {
        public const decimal DeliveryFee = 950.00m;
        public const string DeliveryFeeDescription = "Delivery Fee";

        /// <summary>Delivery lines ("Delivery Fee", and the older "Delivery &amp; Installation Fee").</summary>
        private static readonly Regex DeliveryFeeLine = new(
            @"^delivery(?:\s+(?:and|&)\s+installation)?\s+fee$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static bool IsDeliveryFeeLine(string? description) =>
            DeliveryFeeLine.IsMatch((description ?? string.Empty).Trim());

        /// <summary>
        /// The lines to save, with the delivery line set from the checkbox.
        /// include null (older clients): lines are saved as sent.
        /// include false: any delivery line is dropped.
        /// include true: one delivery line is added at the end, taxed at the first line's
        /// rate; its price is keepPrice (the record's existing delivery price) or the
        /// standard fee. No other lines → no delivery line.
        /// </summary>
        public static List<T> ApplyDeliveryFee<T>(
            IEnumerable<T> items,
            bool? include,
            Func<T, string?> description,
            Func<T, decimal> taxRate,
            Func<decimal, decimal, T> makeLine,
            decimal? keepPrice = null)
        {
            var list = items.ToList();
            if (include == null) return list;

            var lines = list.Where(i => !IsDeliveryFeeLine(description(i))).ToList();
            if (include == true && lines.Count > 0)
                lines.Add(makeLine(keepPrice ?? DeliveryFee, taxRate(lines[0])));
            return lines;
        }

        /// <summary>Price of the first delivery line among saved lines, if any.</summary>
        public static decimal? DeliveryLinePrice<T>(IEnumerable<T> items, Func<T, string?> description, Func<T, decimal> unitPrice)
        {
            foreach (var item in items)
                if (IsDeliveryFeeLine(description(item))) return unitPrice(item);
            return null;
        }
    }
}

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

namespace AwningsAPI.Services
{
    /// <summary>
    /// Cache settings for the product options and prices the quote screens read
    /// (brackets, motors, RAL prices, ...). Entries last an hour, but every change saved
    /// on the Configuration screen calls <see cref="Reset"/> so the screens see it at once
    /// (e.g. a bracket or motor ticked as Default, or a new price).
    /// </summary>
    public static class PricingCache
    {
        private static CancellationTokenSource _reset = new();

        public static MemoryCacheEntryOptions EntryOptions() =>
            new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
                Size = 1
            }.AddExpirationToken(new CancellationChangeToken(_reset.Token));

        /// <summary>Drops every cached option/price entry.</summary>
        public static void Reset()
        {
            var previous = Interlocked.Exchange(ref _reset, new CancellationTokenSource());
            previous.Cancel();
            previous.Dispose();
        }
    }
}


#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// `similar`: the name is like a registered or learned name, but not a variation of it. `new`: the name has no link to a known name.
    /// </summary>
    public enum PublicCampaignBrandNameEventMatch
    {
        /// <summary>
        /// the name is like a registered or learned name, but not a variation of it. `new`: the name has no link to a known name.
        /// </summary>
        New,
        /// <summary>
        /// the name is like a registered or learned name, but not a variation of it. `new`: the name has no link to a known name.
        /// </summary>
        Similar,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicCampaignBrandNameEventMatchExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicCampaignBrandNameEventMatch value)
        {
            return value switch
            {
                PublicCampaignBrandNameEventMatch.New => "new",
                PublicCampaignBrandNameEventMatch.Similar => "similar",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicCampaignBrandNameEventMatch? ToEnum(string value)
        {
            return value switch
            {
                "new" => PublicCampaignBrandNameEventMatch.New,
                "similar" => PublicCampaignBrandNameEventMatch.Similar,
                _ => null,
            };
        }
    }
}
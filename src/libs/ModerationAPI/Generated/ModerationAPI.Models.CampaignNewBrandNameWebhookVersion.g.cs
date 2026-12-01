
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignNewBrandNameWebhookVersion
    {
        /// <summary>
        ///
        /// </summary>
        V2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignNewBrandNameWebhookVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignNewBrandNameWebhookVersion value)
        {
            return value switch
            {
                CampaignNewBrandNameWebhookVersion.V2 => "v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignNewBrandNameWebhookVersion? ToEnum(string value)
        {
            return value switch
            {
                "v2" => CampaignNewBrandNameWebhookVersion.V2,
                _ => null,
            };
        }
    }
}
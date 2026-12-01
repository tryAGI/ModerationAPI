
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignNewWebsiteWebhookVersion
    {
        /// <summary>
        ///
        /// </summary>
        V2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignNewWebsiteWebhookVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignNewWebsiteWebhookVersion value)
        {
            return value switch
            {
                CampaignNewWebsiteWebhookVersion.V2 => "v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignNewWebsiteWebhookVersion? ToEnum(string value)
        {
            return value switch
            {
                "v2" => CampaignNewWebsiteWebhookVersion.V2,
                _ => null,
            };
        }
    }
}
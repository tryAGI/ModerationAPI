
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignClusterNewWebhookVersion
    {
        /// <summary>
        ///
        /// </summary>
        V2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignClusterNewWebhookVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignClusterNewWebhookVersion value)
        {
            return value switch
            {
                CampaignClusterNewWebhookVersion.V2 => "v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignClusterNewWebhookVersion? ToEnum(string value)
        {
            return value switch
            {
                "v2" => CampaignClusterNewWebhookVersion.V2,
                _ => null,
            };
        }
    }
}
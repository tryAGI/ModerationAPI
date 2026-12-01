
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicCampaignClusterEventClusterPurposeVerdict
    {
        /// <summary>
        ///
        /// </summary>
        OffPurpose,
        /// <summary>
        ///
        /// </summary>
        OnPurpose,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicCampaignClusterEventClusterPurposeVerdictExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicCampaignClusterEventClusterPurposeVerdict value)
        {
            return value switch
            {
                PublicCampaignClusterEventClusterPurposeVerdict.OffPurpose => "off_purpose",
                PublicCampaignClusterEventClusterPurposeVerdict.OnPurpose => "on_purpose",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicCampaignClusterEventClusterPurposeVerdict? ToEnum(string value)
        {
            return value switch
            {
                "off_purpose" => PublicCampaignClusterEventClusterPurposeVerdict.OffPurpose,
                "on_purpose" => PublicCampaignClusterEventClusterPurposeVerdict.OnPurpose,
                _ => null,
            };
        }
    }
}
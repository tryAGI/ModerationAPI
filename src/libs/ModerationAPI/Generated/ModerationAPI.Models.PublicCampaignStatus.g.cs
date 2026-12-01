
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Whether the campaign is paused.
    /// </summary>
    public enum PublicCampaignStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Paused,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicCampaignStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicCampaignStatus value)
        {
            return value switch
            {
                PublicCampaignStatus.Active => "active",
                PublicCampaignStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicCampaignStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => PublicCampaignStatus.Active,
                "paused" => PublicCampaignStatus.Paused,
                _ => null,
            };
        }
    }
}
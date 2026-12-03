
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Whether the campaign is paused.
    /// </summary>
    public enum GetCampaignResponseStatus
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
    public static class GetCampaignResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetCampaignResponseStatus value)
        {
            return value switch
            {
                GetCampaignResponseStatus.Active => "active",
                GetCampaignResponseStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetCampaignResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => GetCampaignResponseStatus.Active,
                "paused" => GetCampaignResponseStatus.Paused,
                _ => null,
            };
        }
    }
}
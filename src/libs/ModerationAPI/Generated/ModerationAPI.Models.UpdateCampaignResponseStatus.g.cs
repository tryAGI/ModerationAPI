
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Whether the campaign is paused.
    /// </summary>
    public enum UpdateCampaignResponseStatus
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
    public static class UpdateCampaignResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateCampaignResponseStatus value)
        {
            return value switch
            {
                UpdateCampaignResponseStatus.Active => "active",
                UpdateCampaignResponseStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateCampaignResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => UpdateCampaignResponseStatus.Active,
                "paused" => UpdateCampaignResponseStatus.Paused,
                _ => null,
            };
        }
    }
}
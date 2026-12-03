
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Whether the campaign is paused.
    /// </summary>
    public enum CreateCampaignResponseStatus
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
    public static class CreateCampaignResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateCampaignResponseStatus value)
        {
            return value switch
            {
                CreateCampaignResponseStatus.Active => "active",
                CreateCampaignResponseStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateCampaignResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => CreateCampaignResponseStatus.Active,
                "paused" => CreateCampaignResponseStatus.Paused,
                _ => null,
            };
        }
    }
}
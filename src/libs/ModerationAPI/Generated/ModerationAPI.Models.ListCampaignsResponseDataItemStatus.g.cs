
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Whether the campaign is paused.
    /// </summary>
    public enum ListCampaignsResponseDataItemStatus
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
    public static class ListCampaignsResponseDataItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListCampaignsResponseDataItemStatus value)
        {
            return value switch
            {
                ListCampaignsResponseDataItemStatus.Active => "active",
                ListCampaignsResponseDataItemStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListCampaignsResponseDataItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ListCampaignsResponseDataItemStatus.Active,
                "paused" => ListCampaignsResponseDataItemStatus.Paused,
                _ => null,
            };
        }
    }
}
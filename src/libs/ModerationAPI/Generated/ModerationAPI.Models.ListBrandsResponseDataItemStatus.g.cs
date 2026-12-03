
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Whether the brand is blocked.
    /// </summary>
    public enum ListBrandsResponseDataItemStatus
    {
        /// <summary>
        ///
        /// </summary>
        Blocked,
        /// <summary>
        ///
        /// </summary>
        Enabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListBrandsResponseDataItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListBrandsResponseDataItemStatus value)
        {
            return value switch
            {
                ListBrandsResponseDataItemStatus.Blocked => "blocked",
                ListBrandsResponseDataItemStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListBrandsResponseDataItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "blocked" => ListBrandsResponseDataItemStatus.Blocked,
                "enabled" => ListBrandsResponseDataItemStatus.Enabled,
                _ => null,
            };
        }
    }
}
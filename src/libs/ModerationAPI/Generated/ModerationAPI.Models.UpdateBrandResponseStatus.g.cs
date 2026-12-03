
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Whether the brand is blocked.
    /// </summary>
    public enum UpdateBrandResponseStatus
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
    public static class UpdateBrandResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateBrandResponseStatus value)
        {
            return value switch
            {
                UpdateBrandResponseStatus.Blocked => "blocked",
                UpdateBrandResponseStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateBrandResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "blocked" => UpdateBrandResponseStatus.Blocked,
                "enabled" => UpdateBrandResponseStatus.Enabled,
                _ => null,
            };
        }
    }
}
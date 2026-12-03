
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Whether the brand is blocked.
    /// </summary>
    public enum GetBrandResponseStatus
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
    public static class GetBrandResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetBrandResponseStatus value)
        {
            return value switch
            {
                GetBrandResponseStatus.Blocked => "blocked",
                GetBrandResponseStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetBrandResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "blocked" => GetBrandResponseStatus.Blocked,
                "enabled" => GetBrandResponseStatus.Enabled,
                _ => null,
            };
        }
    }
}
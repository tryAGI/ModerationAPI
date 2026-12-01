
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Whether the brand is blocked.
    /// </summary>
    public enum PublicBrandStatus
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
    public static class PublicBrandStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicBrandStatus value)
        {
            return value switch
            {
                PublicBrandStatus.Blocked => "blocked",
                PublicBrandStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicBrandStatus? ToEnum(string value)
        {
            return value switch
            {
                "blocked" => PublicBrandStatus.Blocked,
                "enabled" => PublicBrandStatus.Enabled,
                _ => null,
            };
        }
    }
}
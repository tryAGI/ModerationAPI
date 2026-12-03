
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Whether the brand is blocked.
    /// </summary>
    public enum CreateBrandResponseStatus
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
    public static class CreateBrandResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateBrandResponseStatus value)
        {
            return value switch
            {
                CreateBrandResponseStatus.Blocked => "blocked",
                CreateBrandResponseStatus.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateBrandResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "blocked" => CreateBrandResponseStatus.Blocked,
                "enabled" => CreateBrandResponseStatus.Enabled,
                _ => null,
            };
        }
    }
}

#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum BrandEnabledWebhookVersion
    {
        /// <summary>
        ///
        /// </summary>
        V2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BrandEnabledWebhookVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BrandEnabledWebhookVersion value)
        {
            return value switch
            {
                BrandEnabledWebhookVersion.V2 => "v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BrandEnabledWebhookVersion? ToEnum(string value)
        {
            return value switch
            {
                "v2" => BrandEnabledWebhookVersion.V2,
                _ => null,
            };
        }
    }
}
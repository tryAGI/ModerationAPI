
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// The kind of value. Numbers are 0 to 1 scores unless `format` is `integer`.
    /// </summary>
    public enum RuleFieldType
    {
        /// <summary>
        ///
        /// </summary>
        Boolean,
        /// <summary>
        ///
        /// </summary>
        Enum,
        /// <summary>
        ///
        /// </summary>
        Number,
        /// <summary>
        ///
        /// </summary>
        OrdinalEnum,
        /// <summary>
        ///
        /// </summary>
        String,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RuleFieldTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RuleFieldType value)
        {
            return value switch
            {
                RuleFieldType.Boolean => "boolean",
                RuleFieldType.Enum => "enum",
                RuleFieldType.Number => "number",
                RuleFieldType.OrdinalEnum => "ordinal_enum",
                RuleFieldType.String => "string",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RuleFieldType? ToEnum(string value)
        {
            return value switch
            {
                "boolean" => RuleFieldType.Boolean,
                "enum" => RuleFieldType.Enum,
                "number" => RuleFieldType.Number,
                "ordinal_enum" => RuleFieldType.OrdinalEnum,
                "string" => RuleFieldType.String,
                _ => null,
            };
        }
    }
}

#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// What content gets when the rule matches: `allow`, `review` or `reject`.
    /// </summary>
    public enum CreateRuleRequestAction
    {
        /// <summary>
        /// `allow`, `review` or `reject`.
        /// </summary>
        Allow,
        /// <summary>
        /// `allow`, `review` or `reject`.
        /// </summary>
        Reject,
        /// <summary>
        /// `allow`, `review` or `reject`.
        /// </summary>
        Review,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateRuleRequestActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateRuleRequestAction value)
        {
            return value switch
            {
                CreateRuleRequestAction.Allow => "allow",
                CreateRuleRequestAction.Reject => "reject",
                CreateRuleRequestAction.Review => "review",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateRuleRequestAction? ToEnum(string value)
        {
            return value switch
            {
                "allow" => CreateRuleRequestAction.Allow,
                "reject" => CreateRuleRequestAction.Reject,
                "review" => CreateRuleRequestAction.Review,
                _ => null,
            };
        }
    }
}
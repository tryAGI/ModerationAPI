
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// What content gets when the rule matches: `allow`, `review` or `reject`.
    /// </summary>
    public enum RuleAction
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
    public static class RuleActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RuleAction value)
        {
            return value switch
            {
                RuleAction.Allow => "allow",
                RuleAction.Reject => "reject",
                RuleAction.Review => "review",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RuleAction? ToEnum(string value)
        {
            return value switch
            {
                "allow" => RuleAction.Allow,
                "reject" => RuleAction.Reject,
                "review" => RuleAction.Review,
                _ => null,
            };
        }
    }
}
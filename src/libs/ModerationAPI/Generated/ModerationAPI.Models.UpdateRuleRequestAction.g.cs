
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// What content gets when the rule matches: `allow`, `review` or `reject`.
    /// </summary>
    public enum UpdateRuleRequestAction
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
    public static class UpdateRuleRequestActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateRuleRequestAction value)
        {
            return value switch
            {
                UpdateRuleRequestAction.Allow => "allow",
                UpdateRuleRequestAction.Reject => "reject",
                UpdateRuleRequestAction.Review => "review",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateRuleRequestAction? ToEnum(string value)
        {
            return value switch
            {
                "allow" => UpdateRuleRequestAction.Allow,
                "reject" => UpdateRuleRequestAction.Reject,
                "review" => UpdateRuleRequestAction.Review,
                _ => null,
            };
        }
    }
}
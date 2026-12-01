
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// What content gets when the rule matches: `allow`, `review` or `reject`.
    /// </summary>
    public enum SimulateRulesRequestRuleAction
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
    public static class SimulateRulesRequestRuleActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SimulateRulesRequestRuleAction value)
        {
            return value switch
            {
                SimulateRulesRequestRuleAction.Allow => "allow",
                SimulateRulesRequestRuleAction.Reject => "reject",
                SimulateRulesRequestRuleAction.Review => "review",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SimulateRulesRequestRuleAction? ToEnum(string value)
        {
            return value switch
            {
                "allow" => SimulateRulesRequestRuleAction.Allow,
                "reject" => SimulateRulesRequestRuleAction.Reject,
                "review" => SimulateRulesRequestRuleAction.Review,
                _ => null,
            };
        }
    }
}
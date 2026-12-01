
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// `FIRST_MATCH`: the first matching rule, by priority, decides the action. `MOST_RESTRICTIVE`: every matching rule counts, and the strictest action wins.
    /// </summary>
    public enum ManagementChannelsUpdateRequestRuleEvaluationMode
    {
        /// <summary>
        /// the first matching rule, by priority, decides the action. `MOST_RESTRICTIVE`: every matching rule counts, and the strictest action wins.
        /// </summary>
        FirstMatch,
        /// <summary>
        /// the first matching rule, by priority, decides the action. `MOST_RESTRICTIVE`: every matching rule counts, and the strictest action wins.
        /// </summary>
        MostRestrictive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ManagementChannelsUpdateRequestRuleEvaluationModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ManagementChannelsUpdateRequestRuleEvaluationMode value)
        {
            return value switch
            {
                ManagementChannelsUpdateRequestRuleEvaluationMode.FirstMatch => "FIRST_MATCH",
                ManagementChannelsUpdateRequestRuleEvaluationMode.MostRestrictive => "MOST_RESTRICTIVE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ManagementChannelsUpdateRequestRuleEvaluationMode? ToEnum(string value)
        {
            return value switch
            {
                "FIRST_MATCH" => ManagementChannelsUpdateRequestRuleEvaluationMode.FirstMatch,
                "MOST_RESTRICTIVE" => ManagementChannelsUpdateRequestRuleEvaluationMode.MostRestrictive,
                _ => null,
            };
        }
    }
}
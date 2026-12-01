
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// `FIRST_MATCH`: the first matching rule, by priority, decides the action. `MOST_RESTRICTIVE`: every matching rule counts, and the strictest action wins.
    /// </summary>
    public enum ChannelRuleEvaluationMode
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
    public static class ChannelRuleEvaluationModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChannelRuleEvaluationMode value)
        {
            return value switch
            {
                ChannelRuleEvaluationMode.FirstMatch => "FIRST_MATCH",
                ChannelRuleEvaluationMode.MostRestrictive => "MOST_RESTRICTIVE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChannelRuleEvaluationMode? ToEnum(string value)
        {
            return value switch
            {
                "FIRST_MATCH" => ChannelRuleEvaluationMode.FirstMatch,
                "MOST_RESTRICTIVE" => ChannelRuleEvaluationMode.MostRestrictive,
                _ => null,
            };
        }
    }
}
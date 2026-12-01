
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// How the rules combine. Defaults to the channel's `ruleEvaluationMode`.
    /// </summary>
    public enum SimulateRulesRequestEvaluationMode
    {
        /// <summary>
        ///
        /// </summary>
        FirstMatch,
        /// <summary>
        ///
        /// </summary>
        MostRestrictive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SimulateRulesRequestEvaluationModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SimulateRulesRequestEvaluationMode value)
        {
            return value switch
            {
                SimulateRulesRequestEvaluationMode.FirstMatch => "FIRST_MATCH",
                SimulateRulesRequestEvaluationMode.MostRestrictive => "MOST_RESTRICTIVE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SimulateRulesRequestEvaluationMode? ToEnum(string value)
        {
            return value switch
            {
                "FIRST_MATCH" => SimulateRulesRequestEvaluationMode.FirstMatch,
                "MOST_RESTRICTIVE" => SimulateRulesRequestEvaluationMode.MostRestrictive,
                _ => null,
            };
        }
    }
}
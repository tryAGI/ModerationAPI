
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// How to compare. The field's `operators` in Get rule fields lists the ones it takes.
    /// </summary>
    public enum RuleConditionOperator
    {
        /// <summary>
        ///
        /// </summary>
        Eq,
        /// <summary>
        ///
        /// </summary>
        Gt,
        /// <summary>
        ///
        /// </summary>
        Gte,
        /// <summary>
        ///
        /// </summary>
        In,
        /// <summary>
        ///
        /// </summary>
        Lt,
        /// <summary>
        ///
        /// </summary>
        Lte,
        /// <summary>
        ///
        /// </summary>
        Neq,
        /// <summary>
        ///
        /// </summary>
        NotIn,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RuleConditionOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RuleConditionOperator value)
        {
            return value switch
            {
                RuleConditionOperator.Eq => "eq",
                RuleConditionOperator.Gt => "gt",
                RuleConditionOperator.Gte => "gte",
                RuleConditionOperator.In => "in",
                RuleConditionOperator.Lt => "lt",
                RuleConditionOperator.Lte => "lte",
                RuleConditionOperator.Neq => "neq",
                RuleConditionOperator.NotIn => "not_in",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RuleConditionOperator? ToEnum(string value)
        {
            return value switch
            {
                "eq" => RuleConditionOperator.Eq,
                "gt" => RuleConditionOperator.Gt,
                "gte" => RuleConditionOperator.Gte,
                "in" => RuleConditionOperator.In,
                "lt" => RuleConditionOperator.Lt,
                "lte" => RuleConditionOperator.Lte,
                "neq" => RuleConditionOperator.Neq,
                "not_in" => RuleConditionOperator.NotIn,
                _ => null,
            };
        }
    }
}
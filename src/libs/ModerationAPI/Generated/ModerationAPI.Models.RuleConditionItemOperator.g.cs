
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum RuleConditionItemOperator
    {
        /// <summary>
        ///
        /// </summary>
        Eq,
        /// <summary>
        ///
        /// </summary>
        Exists,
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
    public static class RuleConditionItemOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RuleConditionItemOperator value)
        {
            return value switch
            {
                RuleConditionItemOperator.Eq => "eq",
                RuleConditionItemOperator.Exists => "exists",
                RuleConditionItemOperator.Gt => "gt",
                RuleConditionItemOperator.Gte => "gte",
                RuleConditionItemOperator.In => "in",
                RuleConditionItemOperator.Lt => "lt",
                RuleConditionItemOperator.Lte => "lte",
                RuleConditionItemOperator.Neq => "neq",
                RuleConditionItemOperator.NotIn => "not_in",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RuleConditionItemOperator? ToEnum(string value)
        {
            return value switch
            {
                "eq" => RuleConditionItemOperator.Eq,
                "exists" => RuleConditionItemOperator.Exists,
                "gt" => RuleConditionItemOperator.Gt,
                "gte" => RuleConditionItemOperator.Gte,
                "in" => RuleConditionItemOperator.In,
                "lt" => RuleConditionItemOperator.Lt,
                "lte" => RuleConditionItemOperator.Lte,
                "neq" => RuleConditionItemOperator.Neq,
                "not_in" => RuleConditionItemOperator.NotIn,
                _ => null,
            };
        }
    }
}
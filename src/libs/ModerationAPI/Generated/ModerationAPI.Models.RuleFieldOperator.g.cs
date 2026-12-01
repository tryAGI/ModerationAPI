
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum RuleFieldOperator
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
    public static class RuleFieldOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RuleFieldOperator value)
        {
            return value switch
            {
                RuleFieldOperator.Eq => "eq",
                RuleFieldOperator.Gt => "gt",
                RuleFieldOperator.Gte => "gte",
                RuleFieldOperator.In => "in",
                RuleFieldOperator.Lt => "lt",
                RuleFieldOperator.Lte => "lte",
                RuleFieldOperator.Neq => "neq",
                RuleFieldOperator.NotIn => "not_in",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RuleFieldOperator? ToEnum(string value)
        {
            return value switch
            {
                "eq" => RuleFieldOperator.Eq,
                "gt" => RuleFieldOperator.Gt,
                "gte" => RuleFieldOperator.Gte,
                "in" => RuleFieldOperator.In,
                "lt" => RuleFieldOperator.Lt,
                "lte" => RuleFieldOperator.Lte,
                "neq" => RuleFieldOperator.Neq,
                "not_in" => RuleFieldOperator.NotIn,
                _ => null,
            };
        }
    }
}
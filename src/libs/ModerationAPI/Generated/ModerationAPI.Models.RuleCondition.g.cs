
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RuleCondition
    {
        /// <summary>
        /// What the condition reads: a field from Get rule fields, for example `policy.toxicity.score` or `author.trust_level`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Field { get; set; }

        /// <summary>
        /// How to compare. The field's `operators` in Get rule fields lists the ones it takes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operator")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.RuleConditionOperatorJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.RuleConditionOperator Operator { get; set; }

        /// <summary>
        /// The value to compare with. Scores are 0 to 1, so 80% is `0.8`; fields with `format: integer` are plain counts. Use a list with `in` and `not_in`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.AnyOfJsonConverter<string, double?, bool?, global::System.Collections.Generic.IList<string>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.AnyOf<string, double?, bool?, global::System.Collections.Generic.IList<string>> Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleCondition" /> class.
        /// </summary>
        /// <param name="field">
        /// What the condition reads: a field from Get rule fields, for example `policy.toxicity.score` or `author.trust_level`.
        /// </param>
        /// <param name="operator">
        /// How to compare. The field's `operators` in Get rule fields lists the ones it takes.
        /// </param>
        /// <param name="value">
        /// The value to compare with. Scores are 0 to 1, so 80% is `0.8`; fields with `format: integer` are plain counts. Use a list with `in` and `not_in`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RuleCondition(
            string field,
            global::ModerationAPI.RuleConditionOperator @operator,
            global::ModerationAPI.AnyOf<string, double?, bool?, global::System.Collections.Generic.IList<string>> value)
        {
            this.Field = field ?? throw new global::System.ArgumentNullException(nameof(field));
            this.Operator = @operator;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleCondition" /> class.
        /// </summary>
        public RuleCondition()
        {
        }

    }
}
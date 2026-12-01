
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SimulateRulesRequestRule
    {
        /// <summary>
        /// A short name, for example "Reject severe toxicity".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The order rules run in: lower runs first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        public int? Priority { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// The conditions, as one group: every condition in it must match (AND). Write it as a list in a list: `[[{ "field": "policy.toxicity.score", "operator": "gte", "value": 0.9 }]]`. For "this or that", make one rule for each.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conditions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ModerationAPI.RuleCondition>> Conditions { get; set; }

        /// <summary>
        /// What content gets when the rule matches: `allow`, `review` or `reject`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.SimulateRulesRequestRuleActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.SimulateRulesRequestRuleAction Action { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulateRulesRequestRule" /> class.
        /// </summary>
        /// <param name="name">
        /// A short name, for example "Reject severe toxicity".
        /// </param>
        /// <param name="conditions">
        /// The conditions, as one group: every condition in it must match (AND). Write it as a list in a list: `[[{ "field": "policy.toxicity.score", "operator": "gte", "value": 0.9 }]]`. For "this or that", make one rule for each.
        /// </param>
        /// <param name="action">
        /// What content gets when the rule matches: `allow`, `review` or `reject`.
        /// </param>
        /// <param name="priority">
        /// The order rules run in: lower runs first.
        /// </param>
        /// <param name="enabled"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SimulateRulesRequestRule(
            string name,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ModerationAPI.RuleCondition>> conditions,
            global::ModerationAPI.SimulateRulesRequestRuleAction action,
            int? priority,
            bool? enabled)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Priority = priority;
            this.Enabled = enabled;
            this.Conditions = conditions ?? throw new global::System.ArgumentNullException(nameof(conditions));
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulateRulesRequestRule" /> class.
        /// </summary>
        public SimulateRulesRequestRule()
        {
        }

    }
}
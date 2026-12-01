
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateRuleRequest
    {
        /// <summary>
        /// A short name, for example "Reject severe toxicity".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// One sentence on what the rule is for.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The order rules run in: lower runs first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        public int? Priority { get; set; }

        /// <summary>
        /// False turns the rule off and keeps it. Delete a rule to remove it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// The conditions, as one group: every condition in it must match (AND). Write it as a list in a list: `[[{ "field": "policy.toxicity.score", "operator": "gte", "value": 0.9 }]]`. For "this or that", make one rule for each.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conditions")]
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ModerationAPI.RuleCondition>>? Conditions { get; set; }

        /// <summary>
        /// What content gets when the rule matches: `allow`, `review` or `reject`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.UpdateRuleRequestActionJsonConverter))]
        public global::ModerationAPI.UpdateRuleRequestAction? Action { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRuleRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// A short name, for example "Reject severe toxicity".
        /// </param>
        /// <param name="description">
        /// One sentence on what the rule is for.
        /// </param>
        /// <param name="priority">
        /// The order rules run in: lower runs first.
        /// </param>
        /// <param name="enabled">
        /// False turns the rule off and keeps it. Delete a rule to remove it.
        /// </param>
        /// <param name="conditions">
        /// The conditions, as one group: every condition in it must match (AND). Write it as a list in a list: `[[{ "field": "policy.toxicity.score", "operator": "gte", "value": 0.9 }]]`. For "this or that", make one rule for each.
        /// </param>
        /// <param name="action">
        /// What content gets when the rule matches: `allow`, `review` or `reject`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateRuleRequest(
            string? name,
            string? description,
            int? priority,
            bool? enabled,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ModerationAPI.RuleCondition>>? conditions,
            global::ModerationAPI.UpdateRuleRequestAction? action)
        {
            this.Name = name;
            this.Description = description;
            this.Priority = priority;
            this.Enabled = enabled;
            this.Conditions = conditions;
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRuleRequest" /> class.
        /// </summary>
        public UpdateRuleRequest()
        {
        }

    }
}
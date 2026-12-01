
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class Rule
    {
        /// <summary>
        /// The ID of the rule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The ID of the channel the rule is on.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channelId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ChannelId { get; set; }

        /// <summary>
        /// Names the rule. Unique in the channel. When the rule decides, results show `rule:&lt;key&gt;` in `recommendation.reason_codes`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The order rules run in: lower runs first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Priority { get; set; }

        /// <summary>
        /// Whether the rule runs. A rule that is off is kept.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// The conditions, as a list of groups. Every condition in a group must match (AND); the rule matches when any group matches (OR).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conditions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ModerationAPI.RuleConditionItem>> Conditions { get; set; }

        /// <summary>
        /// What content gets when the rule matches: `allow`, `review` or `reject`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.RuleActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.RuleAction Action { get; set; }

        /// <summary>
        /// Set when the rule reads fields the channel does not have, for example a policy that is off. Those conditions never match.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warning")]
        public string? Warning { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Rule" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the rule.
        /// </param>
        /// <param name="channelId">
        /// The ID of the channel the rule is on.
        /// </param>
        /// <param name="key">
        /// Names the rule. Unique in the channel. When the rule decides, results show `rule:&lt;key&gt;` in `recommendation.reason_codes`.
        /// </param>
        /// <param name="name"></param>
        /// <param name="priority">
        /// The order rules run in: lower runs first.
        /// </param>
        /// <param name="enabled">
        /// Whether the rule runs. A rule that is off is kept.
        /// </param>
        /// <param name="conditions">
        /// The conditions, as a list of groups. Every condition in a group must match (AND); the rule matches when any group matches (OR).
        /// </param>
        /// <param name="action">
        /// What content gets when the rule matches: `allow`, `review` or `reject`.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="description"></param>
        /// <param name="warning">
        /// Set when the rule reads fields the channel does not have, for example a policy that is off. Those conditions never match.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Rule(
            string id,
            string channelId,
            string key,
            string name,
            int priority,
            bool enabled,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ModerationAPI.RuleConditionItem>> conditions,
            global::ModerationAPI.RuleAction action,
            string createdAt,
            string updatedAt,
            string? description,
            string? warning)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ChannelId = channelId ?? throw new global::System.ArgumentNullException(nameof(channelId));
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Priority = priority;
            this.Enabled = enabled;
            this.Conditions = conditions ?? throw new global::System.ArgumentNullException(nameof(conditions));
            this.Action = action;
            this.Warning = warning;
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.UpdatedAt = updatedAt ?? throw new global::System.ArgumentNullException(nameof(updatedAt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Rule" /> class.
        /// </summary>
        public Rule()
        {
        }

    }
}
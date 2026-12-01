
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SimulateRulesRequest
    {
        /// <summary>
        /// The full set of rules to try, in place of the channel's rules. To try one new rule, send the channel's current rules plus the new one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ModerationAPI.SimulateRulesRequestRule> Rules { get; set; }

        /// <summary>
        /// How the rules combine. Defaults to the channel's `ruleEvaluationMode`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluationMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.SimulateRulesRequestEvaluationModeJsonConverter))]
        public global::ModerationAPI.SimulateRulesRequestEvaluationMode? EvaluationMode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulateRulesRequest" /> class.
        /// </summary>
        /// <param name="rules">
        /// The full set of rules to try, in place of the channel's rules. To try one new rule, send the channel's current rules plus the new one.
        /// </param>
        /// <param name="evaluationMode">
        /// How the rules combine. Defaults to the channel's `ruleEvaluationMode`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SimulateRulesRequest(
            global::System.Collections.Generic.IList<global::ModerationAPI.SimulateRulesRequestRule> rules,
            global::ModerationAPI.SimulateRulesRequestEvaluationMode? evaluationMode)
        {
            this.Rules = rules ?? throw new global::System.ArgumentNullException(nameof(rules));
            this.EvaluationMode = evaluationMode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulateRulesRequest" /> class.
        /// </summary>
        public SimulateRulesRequest()
        {
        }

    }
}
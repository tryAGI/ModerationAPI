
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetRuleFieldsResponse
    {
        /// <summary>
        /// The fields a rule condition on this channel can read. They follow the channel's policies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ModerationAPI.RuleField> Fields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRuleFieldsResponse" /> class.
        /// </summary>
        /// <param name="fields">
        /// The fields a rule condition on this channel can read. They follow the channel's policies.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetRuleFieldsResponse(
            global::System.Collections.Generic.IList<global::ModerationAPI.RuleField> fields)
        {
            this.Fields = fields ?? throw new global::System.ArgumentNullException(nameof(fields));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetRuleFieldsResponse" /> class.
        /// </summary>
        public GetRuleFieldsResponse()
        {
        }

    }
}
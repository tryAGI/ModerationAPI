
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicCampaignClusterEventClusterPurpose
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verdict")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.PublicCampaignClusterEventClusterPurposeVerdictJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.PublicCampaignClusterEventClusterPurposeVerdict Verdict { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicCampaignClusterEventClusterPurpose" /> class.
        /// </summary>
        /// <param name="verdict"></param>
        /// <param name="reason"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicCampaignClusterEventClusterPurpose(
            global::ModerationAPI.PublicCampaignClusterEventClusterPurposeVerdict verdict,
            string? reason)
        {
            this.Verdict = verdict;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicCampaignClusterEventClusterPurpose" /> class.
        /// </summary>
        public PublicCampaignClusterEventClusterPurpose()
        {
        }

    }
}
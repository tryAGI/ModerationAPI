
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicCampaignClusterEventCluster
    {
        /// <summary>
        /// The ID of the cluster.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// `pending`: no person decided yet. `baseline`: what the campaign is expected to send.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.PublicCampaignClusterEventClusterStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.PublicCampaignClusterEventClusterStatus Status { get; set; }

        /// <summary>
        /// What the check found when it compared the messages with the purpose of the campaign. `null`: not checked yet.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("purpose")]
        public global::ModerationAPI.PublicCampaignClusterEventClusterPurpose? Purpose { get; set; }

        /// <summary>
        /// Up to 3 example messages of the cluster.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("examples")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Examples { get; set; }

        /// <summary>
        /// When the cluster was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicCampaignClusterEventCluster" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the cluster.
        /// </param>
        /// <param name="status">
        /// `pending`: no person decided yet. `baseline`: what the campaign is expected to send.
        /// </param>
        /// <param name="examples">
        /// Up to 3 example messages of the cluster.
        /// </param>
        /// <param name="createdAt">
        /// When the cluster was created.
        /// </param>
        /// <param name="purpose">
        /// What the check found when it compared the messages with the purpose of the campaign. `null`: not checked yet.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicCampaignClusterEventCluster(
            string id,
            global::ModerationAPI.PublicCampaignClusterEventClusterStatus status,
            global::System.Collections.Generic.IList<string> examples,
            global::System.DateTime createdAt,
            global::ModerationAPI.PublicCampaignClusterEventClusterPurpose? purpose)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Status = status;
            this.Purpose = purpose;
            this.Examples = examples ?? throw new global::System.ArgumentNullException(nameof(examples));
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicCampaignClusterEventCluster" /> class.
        /// </summary>
        public PublicCampaignClusterEventCluster()
        {
        }

    }
}
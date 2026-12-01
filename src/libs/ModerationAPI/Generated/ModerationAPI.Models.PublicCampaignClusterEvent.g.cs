
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicCampaignClusterEvent
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cluster")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.PublicCampaignClusterEventCluster Cluster { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.PublicCampaign Campaign { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicCampaignClusterEvent" /> class.
        /// </summary>
        /// <param name="cluster"></param>
        /// <param name="campaign"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicCampaignClusterEvent(
            global::ModerationAPI.PublicCampaignClusterEventCluster cluster,
            global::ModerationAPI.PublicCampaign campaign)
        {
            this.Cluster = cluster ?? throw new global::System.ArgumentNullException(nameof(cluster));
            this.Campaign = campaign ?? throw new global::System.ArgumentNullException(nameof(campaign));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicCampaignClusterEvent" /> class.
        /// </summary>
        public PublicCampaignClusterEvent()
        {
        }

    }
}
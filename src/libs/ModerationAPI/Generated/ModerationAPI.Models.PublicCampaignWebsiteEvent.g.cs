
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicCampaignWebsiteEvent
    {
        /// <summary>
        /// The website that a link in the message goes to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("website")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Website { get; set; }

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
        /// Initializes a new instance of the <see cref="PublicCampaignWebsiteEvent" /> class.
        /// </summary>
        /// <param name="website">
        /// The website that a link in the message goes to.
        /// </param>
        /// <param name="campaign"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicCampaignWebsiteEvent(
            string website,
            global::ModerationAPI.PublicCampaign campaign)
        {
            this.Website = website ?? throw new global::System.ArgumentNullException(nameof(website));
            this.Campaign = campaign ?? throw new global::System.ArgumentNullException(nameof(campaign));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicCampaignWebsiteEvent" /> class.
        /// </summary>
        public PublicCampaignWebsiteEvent()
        {
        }

    }
}
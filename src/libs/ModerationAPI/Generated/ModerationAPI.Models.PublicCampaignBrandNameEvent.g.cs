
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicCampaignBrandNameEvent
    {
        /// <summary>
        /// The brand name in the message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("brand_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BrandName { get; set; }

        /// <summary>
        /// `similar`: the name is like a registered or learned name, but not a variation of it. `new`: the name has no link to a known name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.PublicCampaignBrandNameEventMatchJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.PublicCampaignBrandNameEventMatch Match { get; set; }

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
        /// Initializes a new instance of the <see cref="PublicCampaignBrandNameEvent" /> class.
        /// </summary>
        /// <param name="brandName">
        /// The brand name in the message.
        /// </param>
        /// <param name="match">
        /// `similar`: the name is like a registered or learned name, but not a variation of it. `new`: the name has no link to a known name.
        /// </param>
        /// <param name="campaign"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicCampaignBrandNameEvent(
            string brandName,
            global::ModerationAPI.PublicCampaignBrandNameEventMatch match,
            global::ModerationAPI.PublicCampaign campaign)
        {
            this.BrandName = brandName ?? throw new global::System.ArgumentNullException(nameof(brandName));
            this.Match = match;
            this.Campaign = campaign ?? throw new global::System.ArgumentNullException(nameof(campaign));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicCampaignBrandNameEvent" /> class.
        /// </summary>
        public PublicCampaignBrandNameEvent()
        {
        }

    }
}
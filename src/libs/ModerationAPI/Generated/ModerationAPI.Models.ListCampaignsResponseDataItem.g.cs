
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListCampaignsResponseDataItem
    {
        /// <summary>
        /// Your ID for the campaign.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Your ID for the brand that owns the campaign.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("brandId")]
        public string? BrandId { get; set; }

        /// <summary>
        /// The ID of the account.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accountId")]
        public string? AccountId { get; set; }

        /// <summary>
        /// The ID of the sub-account.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subAccountId")]
        public string? SubAccountId { get; set; }

        /// <summary>
        /// The name of the campaign.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The registered use cases, as TCR codes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("useCases")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> UseCases { get; set; }

        /// <summary>
        /// What the campaign is for, as registered.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The brand names in the registration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("registeredBrandNames")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> RegisteredBrandNames { get; set; }

        /// <summary>
        /// The websites in the registration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("websites")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Websites { get; set; }

        /// <summary>
        /// The sample messages in the registration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampleMessages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SampleMessages { get; set; }

        /// <summary>
        /// What the registration declared about the content. `null` means not known.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("declared")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.ListCampaignsResponseDataItemDeclared Declared { get; set; }

        /// <summary>
        /// Whether the campaign is paused.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.ListCampaignsResponseDataItemStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.ListCampaignsResponseDataItemStatus Status { get; set; }

        /// <summary>
        /// When the campaign was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// When the campaign was last changed.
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
        /// Initializes a new instance of the <see cref="ListCampaignsResponseDataItem" /> class.
        /// </summary>
        /// <param name="id">
        /// Your ID for the campaign.
        /// </param>
        /// <param name="useCases">
        /// The registered use cases, as TCR codes.
        /// </param>
        /// <param name="registeredBrandNames">
        /// The brand names in the registration.
        /// </param>
        /// <param name="websites">
        /// The websites in the registration.
        /// </param>
        /// <param name="sampleMessages">
        /// The sample messages in the registration.
        /// </param>
        /// <param name="declared">
        /// What the registration declared about the content. `null` means not known.
        /// </param>
        /// <param name="status">
        /// Whether the campaign is paused.
        /// </param>
        /// <param name="createdAt">
        /// When the campaign was created.
        /// </param>
        /// <param name="updatedAt">
        /// When the campaign was last changed.
        /// </param>
        /// <param name="brandId">
        /// Your ID for the brand that owns the campaign.
        /// </param>
        /// <param name="accountId">
        /// The ID of the account.
        /// </param>
        /// <param name="subAccountId">
        /// The ID of the sub-account.
        /// </param>
        /// <param name="name">
        /// The name of the campaign.
        /// </param>
        /// <param name="description">
        /// What the campaign is for, as registered.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListCampaignsResponseDataItem(
            string id,
            global::System.Collections.Generic.IList<string> useCases,
            global::System.Collections.Generic.IList<string> registeredBrandNames,
            global::System.Collections.Generic.IList<string> websites,
            global::System.Collections.Generic.IList<string> sampleMessages,
            global::ModerationAPI.ListCampaignsResponseDataItemDeclared declared,
            global::ModerationAPI.ListCampaignsResponseDataItemStatus status,
            string createdAt,
            string updatedAt,
            string? brandId,
            string? accountId,
            string? subAccountId,
            string? name,
            string? description)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.BrandId = brandId;
            this.AccountId = accountId;
            this.SubAccountId = subAccountId;
            this.Name = name;
            this.UseCases = useCases ?? throw new global::System.ArgumentNullException(nameof(useCases));
            this.Description = description;
            this.RegisteredBrandNames = registeredBrandNames ?? throw new global::System.ArgumentNullException(nameof(registeredBrandNames));
            this.Websites = websites ?? throw new global::System.ArgumentNullException(nameof(websites));
            this.SampleMessages = sampleMessages ?? throw new global::System.ArgumentNullException(nameof(sampleMessages));
            this.Declared = declared ?? throw new global::System.ArgumentNullException(nameof(declared));
            this.Status = status;
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.UpdatedAt = updatedAt ?? throw new global::System.ArgumentNullException(nameof(updatedAt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCampaignsResponseDataItem" /> class.
        /// </summary>
        public ListCampaignsResponseDataItem()
        {
        }

    }
}
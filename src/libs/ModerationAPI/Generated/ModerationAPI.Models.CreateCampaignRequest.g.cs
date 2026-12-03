
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateCampaignRequest
    {
        /// <summary>
        /// Your ID for the campaign, for example the TCR campaign ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("brandId")]
        public string? BrandId { get; set; }

        /// <summary>
        /// The ID of the account in your system that sends for this campaign.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accountId")]
        public string? AccountId { get; set; }

        /// <summary>
        /// The ID of the sub-account in your system that sends for this campaign.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subAccountId")]
        public string? SubAccountId { get; set; }

        /// <summary>
        /// The name of the campaign.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The registered use cases, as TCR codes, for example `["CUSTOMER_CARE"]`. For a MIXED or LOW_VOLUME campaign, send its sub-use cases, for example `["ACCOUNT_NOTIFICATION", "CUSTOMER_CARE", "MARKETING"]`. Each new group of similar messages is compared with them. Known codes: 2FA, ACCOUNT_NOTIFICATION, CUSTOMER_CARE, DELIVERY_NOTIFICATION, FRAUD_ALERT, HIGHER_EDUCATION, MARKETING, POLLING_VOTING, PUBLIC_SERVICE_ANNOUNCEMENT, SECURITY_ALERT, MIXED, LOW_VOLUME, AGENTS_FRANCHISES, CHARITY, EMERGENCY, K12_EDUCATION, POLITICAL, PROXY, PUBLIC_SAFETY_RESTRICTED, SOCIAL, SWEEPSTAKE. A code that is not in this list is also accepted. Maximum 10.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("useCases")]
        public global::System.Collections.Generic.IList<string>? UseCases { get; set; }

        /// <summary>
        /// What the campaign is for, as registered (for example the TCR campaign description). Each new group of similar messages is compared with it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The brand names in the registration. Messages are expected to use one of them as the sender name. Maximum 20.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("registeredBrandNames")]
        public global::System.Collections.Generic.IList<string>? RegisteredBrandNames { get; set; }

        /// <summary>
        /// The websites in the registration. Links in messages are expected to go to one of them. Maximum 20.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("websites")]
        public global::System.Collections.Generic.IList<string>? Websites { get; set; }

        /// <summary>
        /// The sample messages in the registration. Maximum 20. They are the baseline that later messages are compared with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampleMessages")]
        public global::System.Collections.Generic.IList<string>? SampleMessages { get; set; }

        /// <summary>
        /// What the registration declared about the content. Use `null` for a value that you do not know.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("declared")]
        public global::ModerationAPI.CreateCampaignRequestDeclared? Declared { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCampaignRequest" /> class.
        /// </summary>
        /// <param name="id">
        /// Your ID for the campaign, for example the TCR campaign ID.
        /// </param>
        /// <param name="brandId"></param>
        /// <param name="accountId">
        /// The ID of the account in your system that sends for this campaign.
        /// </param>
        /// <param name="subAccountId">
        /// The ID of the sub-account in your system that sends for this campaign.
        /// </param>
        /// <param name="name">
        /// The name of the campaign.
        /// </param>
        /// <param name="useCases">
        /// The registered use cases, as TCR codes, for example `["CUSTOMER_CARE"]`. For a MIXED or LOW_VOLUME campaign, send its sub-use cases, for example `["ACCOUNT_NOTIFICATION", "CUSTOMER_CARE", "MARKETING"]`. Each new group of similar messages is compared with them. Known codes: 2FA, ACCOUNT_NOTIFICATION, CUSTOMER_CARE, DELIVERY_NOTIFICATION, FRAUD_ALERT, HIGHER_EDUCATION, MARKETING, POLLING_VOTING, PUBLIC_SERVICE_ANNOUNCEMENT, SECURITY_ALERT, MIXED, LOW_VOLUME, AGENTS_FRANCHISES, CHARITY, EMERGENCY, K12_EDUCATION, POLITICAL, PROXY, PUBLIC_SAFETY_RESTRICTED, SOCIAL, SWEEPSTAKE. A code that is not in this list is also accepted. Maximum 10.
        /// </param>
        /// <param name="description">
        /// What the campaign is for, as registered (for example the TCR campaign description). Each new group of similar messages is compared with it.
        /// </param>
        /// <param name="registeredBrandNames">
        /// The brand names in the registration. Messages are expected to use one of them as the sender name. Maximum 20.
        /// </param>
        /// <param name="websites">
        /// The websites in the registration. Links in messages are expected to go to one of them. Maximum 20.
        /// </param>
        /// <param name="sampleMessages">
        /// The sample messages in the registration. Maximum 20. They are the baseline that later messages are compared with.
        /// </param>
        /// <param name="declared">
        /// What the registration declared about the content. Use `null` for a value that you do not know.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateCampaignRequest(
            string id,
            string? brandId,
            string? accountId,
            string? subAccountId,
            string? name,
            global::System.Collections.Generic.IList<string>? useCases,
            string? description,
            global::System.Collections.Generic.IList<string>? registeredBrandNames,
            global::System.Collections.Generic.IList<string>? websites,
            global::System.Collections.Generic.IList<string>? sampleMessages,
            global::ModerationAPI.CreateCampaignRequestDeclared? declared)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.BrandId = brandId;
            this.AccountId = accountId;
            this.SubAccountId = subAccountId;
            this.Name = name;
            this.UseCases = useCases;
            this.Description = description;
            this.RegisteredBrandNames = registeredBrandNames;
            this.Websites = websites;
            this.SampleMessages = sampleMessages;
            this.Declared = declared;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCampaignRequest" /> class.
        /// </summary>
        public CreateCampaignRequest()
        {
        }

    }
}
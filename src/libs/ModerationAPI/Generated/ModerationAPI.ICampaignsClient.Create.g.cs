#nullable enable

namespace ModerationAPI
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Create a campaign<br/>
        /// Create a campaign with its registration. Create each campaign before it sends its first message, so its messages are checked against the registration from the first message. A moderation request with an unknown campaign ID creates a campaign with no registration. Use the update endpoint to add the registration to such a campaign.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ModerationAPI.ApiException"></exception>
        /// <remarks>
        /// import { ModerationApi } from "@moderation-api/sdk";<br/>
        /// const moderationApi = new ModerationApi({<br/>
        ///   secretKey: process.env["MODAPI_SECRET_KEY"] ?? "",<br/>
        /// });<br/>
        /// async function run() {<br/>
        ///   const result = await moderationApi.campaigns.create({<br/>
        ///     id: "CX7Y2KP",<br/>
        ///     brandId: "BQ4N8ZR",<br/>
        ///     name: "Order updates",<br/>
        ///     useCases: [<br/>
        ///       "CUSTOMER_CARE",<br/>
        ///       "DELIVERY_NOTIFICATION",<br/>
        ///     ],<br/>
        ///     description: "Shipping and delivery updates for orders placed on our web shop.",<br/>
        ///     registeredBrandNames: [<br/>
        ///       "Nordic Parcel",<br/>
        ///     ],<br/>
        ///     websites: [<br/>
        ///       "nordicparcel.dk",<br/>
        ///     ],<br/>
        ///     sampleMessages: [<br/>
        ///       "Nordic Parcel: Your order 4821 has shipped. Track it at nordicparcel.dk/t/4821",<br/>
        ///     ],<br/>
        ///     declared: {<br/>
        ///       links: true,<br/>
        ///       phoneNumbers: false,<br/>
        ///       lending: false,<br/>
        ///       ageGated: false,<br/>
        ///     },<br/>
        ///   });<br/>
        ///   console.log(result);<br/>
        /// }<br/>
        /// run();
        /// </remarks>
        global::System.Threading.Tasks.Task<global::ModerationAPI.CreateCampaignResponse> CreateAsync(

            global::ModerationAPI.CreateCampaignRequest request,
            string? projectId = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a campaign<br/>
        /// Create a campaign with its registration. Create each campaign before it sends its first message, so its messages are checked against the registration from the first message. A moderation request with an unknown campaign ID creates a campaign with no registration. Use the update endpoint to add the registration to such a campaign.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ModerationAPI.ApiException"></exception>
        /// <remarks>
        /// import { ModerationApi } from "@moderation-api/sdk";<br/>
        /// const moderationApi = new ModerationApi({<br/>
        ///   secretKey: process.env["MODAPI_SECRET_KEY"] ?? "",<br/>
        /// });<br/>
        /// async function run() {<br/>
        ///   const result = await moderationApi.campaigns.create({<br/>
        ///     id: "CX7Y2KP",<br/>
        ///     brandId: "BQ4N8ZR",<br/>
        ///     name: "Order updates",<br/>
        ///     useCases: [<br/>
        ///       "CUSTOMER_CARE",<br/>
        ///       "DELIVERY_NOTIFICATION",<br/>
        ///     ],<br/>
        ///     description: "Shipping and delivery updates for orders placed on our web shop.",<br/>
        ///     registeredBrandNames: [<br/>
        ///       "Nordic Parcel",<br/>
        ///     ],<br/>
        ///     websites: [<br/>
        ///       "nordicparcel.dk",<br/>
        ///     ],<br/>
        ///     sampleMessages: [<br/>
        ///       "Nordic Parcel: Your order 4821 has shipped. Track it at nordicparcel.dk/t/4821",<br/>
        ///     ],<br/>
        ///     declared: {<br/>
        ///       links: true,<br/>
        ///       phoneNumbers: false,<br/>
        ///       lending: false,<br/>
        ///       ageGated: false,<br/>
        ///     },<br/>
        ///   });<br/>
        ///   console.log(result);<br/>
        /// }<br/>
        /// run();
        /// </remarks>
        global::System.Threading.Tasks.Task<global::ModerationAPI.AutoSDKHttpResponse<global::ModerationAPI.CreateCampaignResponse>> CreateAsResponseAsync(

            global::ModerationAPI.CreateCampaignRequest request,
            string? projectId = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a campaign<br/>
        /// Create a campaign with its registration. Create each campaign before it sends its first message, so its messages are checked against the registration from the first message. A moderation request with an unknown campaign ID creates a campaign with no registration. Use the update endpoint to add the registration to such a campaign.
        /// </summary>
        /// <param name="projectId"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ModerationAPI.CreateCampaignResponse> CreateAsync(
            string id,
            string? projectId = default,
            string? brandId = default,
            string? accountId = default,
            string? subAccountId = default,
            string? name = default,
            global::System.Collections.Generic.IList<string>? useCases = default,
            string? description = default,
            global::System.Collections.Generic.IList<string>? registeredBrandNames = default,
            global::System.Collections.Generic.IList<string>? websites = default,
            global::System.Collections.Generic.IList<string>? sampleMessages = default,
            global::ModerationAPI.CreateCampaignRequestDeclared? declared = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
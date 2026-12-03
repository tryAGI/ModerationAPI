
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"campaign_cluster.rejected","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"cluster":{"id":"clu_8f2k1m","status":"rejected","purpose":{"verdict":"off_purpose","reason":"The messages offer cash loans, not appointment reminders."},"examples":["Get up to $5,000 today with Quickbridge Cash. Apply: quickbridge-cash.example"],"created_at":"2026-11-30T11:40:00.000Z"},"campaign":{"id":"CD4MK7R","brandId":"BX2PL9Q","accountId":"acct_123","subAccountId":null,"name":"Appointment reminders","useCases":["CUSTOMER_CARE"],"description":"Appointment reminders for patients of Marlowe Dental Care.","registeredBrandNames":["Marlowe Dental Care"],"websites":["marlowedental.example"],"sampleMessages":["Marlowe Dental Care: your appointment is tomorrow at 10:00. Reply STOP to opt out."],"declared":{"links":true,"phoneNumbers":false,"lending":false,"ageGated":false},"status":"active","createdAt":"2026-11-01T09:00:00.000Z","updatedAt":"2026-11-20T09:00:00.000Z"}}}}
    /// </summary>
    public sealed partial class CampaignClusterRejectedEvent
    {
        /// <summary>
        /// Stable event ID. Use this to dedupe retries.<br/>
        /// Example: evt_clxxx...
        /// </summary>
        /// <example>evt_clxxx...</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The event type.<br/>
        /// Example: campaign_cluster.rejected
        /// </summary>
        /// <default>"campaign_cluster.rejected"</default>
        /// <example>campaign_cluster.rejected</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "campaign_cluster.rejected";

        /// <summary>
        /// Example: v2
        /// </summary>
        /// <default>"v2"</default>
        /// <example>v2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_version")]
        public string ApiVersion { get; set; } = "v2";

        /// <summary>
        /// ISO 8601 timestamp of when the event was emitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime Created { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.CampaignClusterRejectedEventData Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignClusterRejectedEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// Stable event ID. Use this to dedupe retries.<br/>
        /// Example: evt_clxxx...
        /// </param>
        /// <param name="created">
        /// ISO 8601 timestamp of when the event was emitted.
        /// </param>
        /// <param name="data"></param>
        /// <param name="type">
        /// The event type.<br/>
        /// Example: campaign_cluster.rejected
        /// </param>
        /// <param name="apiVersion">
        /// Example: v2
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignClusterRejectedEvent(
            string id,
            global::System.DateTime created,
            global::ModerationAPI.CampaignClusterRejectedEventData data,
            string type = "campaign_cluster.rejected",
            string apiVersion = "v2")
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Type = type;
            this.ApiVersion = apiVersion;
            this.Created = created;
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignClusterRejectedEvent" /> class.
        /// </summary>
        public CampaignClusterRejectedEvent()
        {
        }

    }
}
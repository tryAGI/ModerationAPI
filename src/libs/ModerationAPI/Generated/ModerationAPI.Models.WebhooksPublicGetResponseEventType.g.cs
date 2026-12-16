
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum WebhooksPublicGetResponseEventType
    {
        /// <summary>
        ///
        /// </summary>
        AuthorAction,
        /// <summary>
        ///
        /// </summary>
        AuthorBlocked,
        /// <summary>
        ///
        /// </summary>
        AuthorSuspended,
        /// <summary>
        ///
        /// </summary>
        AuthorTrustLevelChanged,
        /// <summary>
        ///
        /// </summary>
        AuthorUnblocked,
        /// <summary>
        ///
        /// </summary>
        AuthorUpdated,
        /// <summary>
        ///
        /// </summary>
        BrandBlocked,
        /// <summary>
        ///
        /// </summary>
        BrandEnabled,
        /// <summary>
        ///
        /// </summary>
        CampaignClusterAllowed,
        /// <summary>
        ///
        /// </summary>
        CampaignClusterNew,
        /// <summary>
        ///
        /// </summary>
        CampaignClusterRejected,
        /// <summary>
        ///
        /// </summary>
        CampaignNewBrandName,
        /// <summary>
        ///
        /// </summary>
        CampaignNewWebsite,
        /// <summary>
        ///
        /// </summary>
        CampaignPaused,
        /// <summary>
        ///
        /// </summary>
        CampaignResumed,
        /// <summary>
        ///
        /// </summary>
        ContentAllowed,
        /// <summary>
        ///
        /// </summary>
        ContentRejected,
        /// <summary>
        ///
        /// </summary>
        QueueItemAction,
        /// <summary>
        ///
        /// </summary>
        QueueItemAllowed,
        /// <summary>
        ///
        /// </summary>
        QueueItemCompleted,
        /// <summary>
        ///
        /// </summary>
        QueueItemNew,
        /// <summary>
        ///
        /// </summary>
        QueueItemRejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class WebhooksPublicGetResponseEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WebhooksPublicGetResponseEventType value)
        {
            return value switch
            {
                WebhooksPublicGetResponseEventType.AuthorAction => "AUTHOR_ACTION",
                WebhooksPublicGetResponseEventType.AuthorBlocked => "AUTHOR_BLOCKED",
                WebhooksPublicGetResponseEventType.AuthorSuspended => "AUTHOR_SUSPENDED",
                WebhooksPublicGetResponseEventType.AuthorTrustLevelChanged => "AUTHOR_TRUST_LEVEL_CHANGED",
                WebhooksPublicGetResponseEventType.AuthorUnblocked => "AUTHOR_UNBLOCKED",
                WebhooksPublicGetResponseEventType.AuthorUpdated => "AUTHOR_UPDATED",
                WebhooksPublicGetResponseEventType.BrandBlocked => "BRAND_BLOCKED",
                WebhooksPublicGetResponseEventType.BrandEnabled => "BRAND_ENABLED",
                WebhooksPublicGetResponseEventType.CampaignClusterAllowed => "CAMPAIGN_CLUSTER_ALLOWED",
                WebhooksPublicGetResponseEventType.CampaignClusterNew => "CAMPAIGN_CLUSTER_NEW",
                WebhooksPublicGetResponseEventType.CampaignClusterRejected => "CAMPAIGN_CLUSTER_REJECTED",
                WebhooksPublicGetResponseEventType.CampaignNewBrandName => "CAMPAIGN_NEW_BRAND_NAME",
                WebhooksPublicGetResponseEventType.CampaignNewWebsite => "CAMPAIGN_NEW_WEBSITE",
                WebhooksPublicGetResponseEventType.CampaignPaused => "CAMPAIGN_PAUSED",
                WebhooksPublicGetResponseEventType.CampaignResumed => "CAMPAIGN_RESUMED",
                WebhooksPublicGetResponseEventType.ContentAllowed => "CONTENT_ALLOWED",
                WebhooksPublicGetResponseEventType.ContentRejected => "CONTENT_REJECTED",
                WebhooksPublicGetResponseEventType.QueueItemAction => "QUEUE_ITEM_ACTION",
                WebhooksPublicGetResponseEventType.QueueItemAllowed => "QUEUE_ITEM_ALLOWED",
                WebhooksPublicGetResponseEventType.QueueItemCompleted => "QUEUE_ITEM_COMPLETED",
                WebhooksPublicGetResponseEventType.QueueItemNew => "QUEUE_ITEM_NEW",
                WebhooksPublicGetResponseEventType.QueueItemRejected => "QUEUE_ITEM_REJECTED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WebhooksPublicGetResponseEventType? ToEnum(string value)
        {
            return value switch
            {
                "AUTHOR_ACTION" => WebhooksPublicGetResponseEventType.AuthorAction,
                "AUTHOR_BLOCKED" => WebhooksPublicGetResponseEventType.AuthorBlocked,
                "AUTHOR_SUSPENDED" => WebhooksPublicGetResponseEventType.AuthorSuspended,
                "AUTHOR_TRUST_LEVEL_CHANGED" => WebhooksPublicGetResponseEventType.AuthorTrustLevelChanged,
                "AUTHOR_UNBLOCKED" => WebhooksPublicGetResponseEventType.AuthorUnblocked,
                "AUTHOR_UPDATED" => WebhooksPublicGetResponseEventType.AuthorUpdated,
                "BRAND_BLOCKED" => WebhooksPublicGetResponseEventType.BrandBlocked,
                "BRAND_ENABLED" => WebhooksPublicGetResponseEventType.BrandEnabled,
                "CAMPAIGN_CLUSTER_ALLOWED" => WebhooksPublicGetResponseEventType.CampaignClusterAllowed,
                "CAMPAIGN_CLUSTER_NEW" => WebhooksPublicGetResponseEventType.CampaignClusterNew,
                "CAMPAIGN_CLUSTER_REJECTED" => WebhooksPublicGetResponseEventType.CampaignClusterRejected,
                "CAMPAIGN_NEW_BRAND_NAME" => WebhooksPublicGetResponseEventType.CampaignNewBrandName,
                "CAMPAIGN_NEW_WEBSITE" => WebhooksPublicGetResponseEventType.CampaignNewWebsite,
                "CAMPAIGN_PAUSED" => WebhooksPublicGetResponseEventType.CampaignPaused,
                "CAMPAIGN_RESUMED" => WebhooksPublicGetResponseEventType.CampaignResumed,
                "CONTENT_ALLOWED" => WebhooksPublicGetResponseEventType.ContentAllowed,
                "CONTENT_REJECTED" => WebhooksPublicGetResponseEventType.ContentRejected,
                "QUEUE_ITEM_ACTION" => WebhooksPublicGetResponseEventType.QueueItemAction,
                "QUEUE_ITEM_ALLOWED" => WebhooksPublicGetResponseEventType.QueueItemAllowed,
                "QUEUE_ITEM_COMPLETED" => WebhooksPublicGetResponseEventType.QueueItemCompleted,
                "QUEUE_ITEM_NEW" => WebhooksPublicGetResponseEventType.QueueItemNew,
                "QUEUE_ITEM_REJECTED" => WebhooksPublicGetResponseEventType.QueueItemRejected,
                _ => null,
            };
        }
    }
}
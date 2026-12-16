
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum WebhooksPublicCreateRequestEventType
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
    public static class WebhooksPublicCreateRequestEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WebhooksPublicCreateRequestEventType value)
        {
            return value switch
            {
                WebhooksPublicCreateRequestEventType.AuthorAction => "AUTHOR_ACTION",
                WebhooksPublicCreateRequestEventType.AuthorBlocked => "AUTHOR_BLOCKED",
                WebhooksPublicCreateRequestEventType.AuthorSuspended => "AUTHOR_SUSPENDED",
                WebhooksPublicCreateRequestEventType.AuthorTrustLevelChanged => "AUTHOR_TRUST_LEVEL_CHANGED",
                WebhooksPublicCreateRequestEventType.AuthorUnblocked => "AUTHOR_UNBLOCKED",
                WebhooksPublicCreateRequestEventType.AuthorUpdated => "AUTHOR_UPDATED",
                WebhooksPublicCreateRequestEventType.BrandBlocked => "BRAND_BLOCKED",
                WebhooksPublicCreateRequestEventType.BrandEnabled => "BRAND_ENABLED",
                WebhooksPublicCreateRequestEventType.CampaignClusterAllowed => "CAMPAIGN_CLUSTER_ALLOWED",
                WebhooksPublicCreateRequestEventType.CampaignClusterNew => "CAMPAIGN_CLUSTER_NEW",
                WebhooksPublicCreateRequestEventType.CampaignClusterRejected => "CAMPAIGN_CLUSTER_REJECTED",
                WebhooksPublicCreateRequestEventType.CampaignNewBrandName => "CAMPAIGN_NEW_BRAND_NAME",
                WebhooksPublicCreateRequestEventType.CampaignNewWebsite => "CAMPAIGN_NEW_WEBSITE",
                WebhooksPublicCreateRequestEventType.CampaignPaused => "CAMPAIGN_PAUSED",
                WebhooksPublicCreateRequestEventType.CampaignResumed => "CAMPAIGN_RESUMED",
                WebhooksPublicCreateRequestEventType.ContentAllowed => "CONTENT_ALLOWED",
                WebhooksPublicCreateRequestEventType.ContentRejected => "CONTENT_REJECTED",
                WebhooksPublicCreateRequestEventType.QueueItemAction => "QUEUE_ITEM_ACTION",
                WebhooksPublicCreateRequestEventType.QueueItemAllowed => "QUEUE_ITEM_ALLOWED",
                WebhooksPublicCreateRequestEventType.QueueItemCompleted => "QUEUE_ITEM_COMPLETED",
                WebhooksPublicCreateRequestEventType.QueueItemNew => "QUEUE_ITEM_NEW",
                WebhooksPublicCreateRequestEventType.QueueItemRejected => "QUEUE_ITEM_REJECTED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WebhooksPublicCreateRequestEventType? ToEnum(string value)
        {
            return value switch
            {
                "AUTHOR_ACTION" => WebhooksPublicCreateRequestEventType.AuthorAction,
                "AUTHOR_BLOCKED" => WebhooksPublicCreateRequestEventType.AuthorBlocked,
                "AUTHOR_SUSPENDED" => WebhooksPublicCreateRequestEventType.AuthorSuspended,
                "AUTHOR_TRUST_LEVEL_CHANGED" => WebhooksPublicCreateRequestEventType.AuthorTrustLevelChanged,
                "AUTHOR_UNBLOCKED" => WebhooksPublicCreateRequestEventType.AuthorUnblocked,
                "AUTHOR_UPDATED" => WebhooksPublicCreateRequestEventType.AuthorUpdated,
                "BRAND_BLOCKED" => WebhooksPublicCreateRequestEventType.BrandBlocked,
                "BRAND_ENABLED" => WebhooksPublicCreateRequestEventType.BrandEnabled,
                "CAMPAIGN_CLUSTER_ALLOWED" => WebhooksPublicCreateRequestEventType.CampaignClusterAllowed,
                "CAMPAIGN_CLUSTER_NEW" => WebhooksPublicCreateRequestEventType.CampaignClusterNew,
                "CAMPAIGN_CLUSTER_REJECTED" => WebhooksPublicCreateRequestEventType.CampaignClusterRejected,
                "CAMPAIGN_NEW_BRAND_NAME" => WebhooksPublicCreateRequestEventType.CampaignNewBrandName,
                "CAMPAIGN_NEW_WEBSITE" => WebhooksPublicCreateRequestEventType.CampaignNewWebsite,
                "CAMPAIGN_PAUSED" => WebhooksPublicCreateRequestEventType.CampaignPaused,
                "CAMPAIGN_RESUMED" => WebhooksPublicCreateRequestEventType.CampaignResumed,
                "CONTENT_ALLOWED" => WebhooksPublicCreateRequestEventType.ContentAllowed,
                "CONTENT_REJECTED" => WebhooksPublicCreateRequestEventType.ContentRejected,
                "QUEUE_ITEM_ACTION" => WebhooksPublicCreateRequestEventType.QueueItemAction,
                "QUEUE_ITEM_ALLOWED" => WebhooksPublicCreateRequestEventType.QueueItemAllowed,
                "QUEUE_ITEM_COMPLETED" => WebhooksPublicCreateRequestEventType.QueueItemCompleted,
                "QUEUE_ITEM_NEW" => WebhooksPublicCreateRequestEventType.QueueItemNew,
                "QUEUE_ITEM_REJECTED" => WebhooksPublicCreateRequestEventType.QueueItemRejected,
                _ => null,
            };
        }
    }
}
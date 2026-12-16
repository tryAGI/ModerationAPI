
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum WebhooksPublicCreateResponseEventType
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
    public static class WebhooksPublicCreateResponseEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WebhooksPublicCreateResponseEventType value)
        {
            return value switch
            {
                WebhooksPublicCreateResponseEventType.AuthorAction => "AUTHOR_ACTION",
                WebhooksPublicCreateResponseEventType.AuthorBlocked => "AUTHOR_BLOCKED",
                WebhooksPublicCreateResponseEventType.AuthorSuspended => "AUTHOR_SUSPENDED",
                WebhooksPublicCreateResponseEventType.AuthorTrustLevelChanged => "AUTHOR_TRUST_LEVEL_CHANGED",
                WebhooksPublicCreateResponseEventType.AuthorUnblocked => "AUTHOR_UNBLOCKED",
                WebhooksPublicCreateResponseEventType.AuthorUpdated => "AUTHOR_UPDATED",
                WebhooksPublicCreateResponseEventType.BrandBlocked => "BRAND_BLOCKED",
                WebhooksPublicCreateResponseEventType.BrandEnabled => "BRAND_ENABLED",
                WebhooksPublicCreateResponseEventType.CampaignClusterAllowed => "CAMPAIGN_CLUSTER_ALLOWED",
                WebhooksPublicCreateResponseEventType.CampaignClusterNew => "CAMPAIGN_CLUSTER_NEW",
                WebhooksPublicCreateResponseEventType.CampaignClusterRejected => "CAMPAIGN_CLUSTER_REJECTED",
                WebhooksPublicCreateResponseEventType.CampaignNewBrandName => "CAMPAIGN_NEW_BRAND_NAME",
                WebhooksPublicCreateResponseEventType.CampaignNewWebsite => "CAMPAIGN_NEW_WEBSITE",
                WebhooksPublicCreateResponseEventType.CampaignPaused => "CAMPAIGN_PAUSED",
                WebhooksPublicCreateResponseEventType.CampaignResumed => "CAMPAIGN_RESUMED",
                WebhooksPublicCreateResponseEventType.ContentAllowed => "CONTENT_ALLOWED",
                WebhooksPublicCreateResponseEventType.ContentRejected => "CONTENT_REJECTED",
                WebhooksPublicCreateResponseEventType.QueueItemAction => "QUEUE_ITEM_ACTION",
                WebhooksPublicCreateResponseEventType.QueueItemAllowed => "QUEUE_ITEM_ALLOWED",
                WebhooksPublicCreateResponseEventType.QueueItemCompleted => "QUEUE_ITEM_COMPLETED",
                WebhooksPublicCreateResponseEventType.QueueItemNew => "QUEUE_ITEM_NEW",
                WebhooksPublicCreateResponseEventType.QueueItemRejected => "QUEUE_ITEM_REJECTED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WebhooksPublicCreateResponseEventType? ToEnum(string value)
        {
            return value switch
            {
                "AUTHOR_ACTION" => WebhooksPublicCreateResponseEventType.AuthorAction,
                "AUTHOR_BLOCKED" => WebhooksPublicCreateResponseEventType.AuthorBlocked,
                "AUTHOR_SUSPENDED" => WebhooksPublicCreateResponseEventType.AuthorSuspended,
                "AUTHOR_TRUST_LEVEL_CHANGED" => WebhooksPublicCreateResponseEventType.AuthorTrustLevelChanged,
                "AUTHOR_UNBLOCKED" => WebhooksPublicCreateResponseEventType.AuthorUnblocked,
                "AUTHOR_UPDATED" => WebhooksPublicCreateResponseEventType.AuthorUpdated,
                "BRAND_BLOCKED" => WebhooksPublicCreateResponseEventType.BrandBlocked,
                "BRAND_ENABLED" => WebhooksPublicCreateResponseEventType.BrandEnabled,
                "CAMPAIGN_CLUSTER_ALLOWED" => WebhooksPublicCreateResponseEventType.CampaignClusterAllowed,
                "CAMPAIGN_CLUSTER_NEW" => WebhooksPublicCreateResponseEventType.CampaignClusterNew,
                "CAMPAIGN_CLUSTER_REJECTED" => WebhooksPublicCreateResponseEventType.CampaignClusterRejected,
                "CAMPAIGN_NEW_BRAND_NAME" => WebhooksPublicCreateResponseEventType.CampaignNewBrandName,
                "CAMPAIGN_NEW_WEBSITE" => WebhooksPublicCreateResponseEventType.CampaignNewWebsite,
                "CAMPAIGN_PAUSED" => WebhooksPublicCreateResponseEventType.CampaignPaused,
                "CAMPAIGN_RESUMED" => WebhooksPublicCreateResponseEventType.CampaignResumed,
                "CONTENT_ALLOWED" => WebhooksPublicCreateResponseEventType.ContentAllowed,
                "CONTENT_REJECTED" => WebhooksPublicCreateResponseEventType.ContentRejected,
                "QUEUE_ITEM_ACTION" => WebhooksPublicCreateResponseEventType.QueueItemAction,
                "QUEUE_ITEM_ALLOWED" => WebhooksPublicCreateResponseEventType.QueueItemAllowed,
                "QUEUE_ITEM_COMPLETED" => WebhooksPublicCreateResponseEventType.QueueItemCompleted,
                "QUEUE_ITEM_NEW" => WebhooksPublicCreateResponseEventType.QueueItemNew,
                "QUEUE_ITEM_REJECTED" => WebhooksPublicCreateResponseEventType.QueueItemRejected,
                _ => null,
            };
        }
    }
}
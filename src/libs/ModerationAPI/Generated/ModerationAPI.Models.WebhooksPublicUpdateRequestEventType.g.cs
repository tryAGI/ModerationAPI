
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum WebhooksPublicUpdateRequestEventType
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
    public static class WebhooksPublicUpdateRequestEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WebhooksPublicUpdateRequestEventType value)
        {
            return value switch
            {
                WebhooksPublicUpdateRequestEventType.AuthorAction => "AUTHOR_ACTION",
                WebhooksPublicUpdateRequestEventType.AuthorBlocked => "AUTHOR_BLOCKED",
                WebhooksPublicUpdateRequestEventType.AuthorSuspended => "AUTHOR_SUSPENDED",
                WebhooksPublicUpdateRequestEventType.AuthorTrustLevelChanged => "AUTHOR_TRUST_LEVEL_CHANGED",
                WebhooksPublicUpdateRequestEventType.AuthorUnblocked => "AUTHOR_UNBLOCKED",
                WebhooksPublicUpdateRequestEventType.AuthorUpdated => "AUTHOR_UPDATED",
                WebhooksPublicUpdateRequestEventType.BrandBlocked => "BRAND_BLOCKED",
                WebhooksPublicUpdateRequestEventType.BrandEnabled => "BRAND_ENABLED",
                WebhooksPublicUpdateRequestEventType.CampaignClusterAllowed => "CAMPAIGN_CLUSTER_ALLOWED",
                WebhooksPublicUpdateRequestEventType.CampaignClusterNew => "CAMPAIGN_CLUSTER_NEW",
                WebhooksPublicUpdateRequestEventType.CampaignClusterRejected => "CAMPAIGN_CLUSTER_REJECTED",
                WebhooksPublicUpdateRequestEventType.CampaignNewBrandName => "CAMPAIGN_NEW_BRAND_NAME",
                WebhooksPublicUpdateRequestEventType.CampaignNewWebsite => "CAMPAIGN_NEW_WEBSITE",
                WebhooksPublicUpdateRequestEventType.CampaignPaused => "CAMPAIGN_PAUSED",
                WebhooksPublicUpdateRequestEventType.CampaignResumed => "CAMPAIGN_RESUMED",
                WebhooksPublicUpdateRequestEventType.ContentAllowed => "CONTENT_ALLOWED",
                WebhooksPublicUpdateRequestEventType.ContentRejected => "CONTENT_REJECTED",
                WebhooksPublicUpdateRequestEventType.QueueItemAction => "QUEUE_ITEM_ACTION",
                WebhooksPublicUpdateRequestEventType.QueueItemAllowed => "QUEUE_ITEM_ALLOWED",
                WebhooksPublicUpdateRequestEventType.QueueItemCompleted => "QUEUE_ITEM_COMPLETED",
                WebhooksPublicUpdateRequestEventType.QueueItemNew => "QUEUE_ITEM_NEW",
                WebhooksPublicUpdateRequestEventType.QueueItemRejected => "QUEUE_ITEM_REJECTED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WebhooksPublicUpdateRequestEventType? ToEnum(string value)
        {
            return value switch
            {
                "AUTHOR_ACTION" => WebhooksPublicUpdateRequestEventType.AuthorAction,
                "AUTHOR_BLOCKED" => WebhooksPublicUpdateRequestEventType.AuthorBlocked,
                "AUTHOR_SUSPENDED" => WebhooksPublicUpdateRequestEventType.AuthorSuspended,
                "AUTHOR_TRUST_LEVEL_CHANGED" => WebhooksPublicUpdateRequestEventType.AuthorTrustLevelChanged,
                "AUTHOR_UNBLOCKED" => WebhooksPublicUpdateRequestEventType.AuthorUnblocked,
                "AUTHOR_UPDATED" => WebhooksPublicUpdateRequestEventType.AuthorUpdated,
                "BRAND_BLOCKED" => WebhooksPublicUpdateRequestEventType.BrandBlocked,
                "BRAND_ENABLED" => WebhooksPublicUpdateRequestEventType.BrandEnabled,
                "CAMPAIGN_CLUSTER_ALLOWED" => WebhooksPublicUpdateRequestEventType.CampaignClusterAllowed,
                "CAMPAIGN_CLUSTER_NEW" => WebhooksPublicUpdateRequestEventType.CampaignClusterNew,
                "CAMPAIGN_CLUSTER_REJECTED" => WebhooksPublicUpdateRequestEventType.CampaignClusterRejected,
                "CAMPAIGN_NEW_BRAND_NAME" => WebhooksPublicUpdateRequestEventType.CampaignNewBrandName,
                "CAMPAIGN_NEW_WEBSITE" => WebhooksPublicUpdateRequestEventType.CampaignNewWebsite,
                "CAMPAIGN_PAUSED" => WebhooksPublicUpdateRequestEventType.CampaignPaused,
                "CAMPAIGN_RESUMED" => WebhooksPublicUpdateRequestEventType.CampaignResumed,
                "CONTENT_ALLOWED" => WebhooksPublicUpdateRequestEventType.ContentAllowed,
                "CONTENT_REJECTED" => WebhooksPublicUpdateRequestEventType.ContentRejected,
                "QUEUE_ITEM_ACTION" => WebhooksPublicUpdateRequestEventType.QueueItemAction,
                "QUEUE_ITEM_ALLOWED" => WebhooksPublicUpdateRequestEventType.QueueItemAllowed,
                "QUEUE_ITEM_COMPLETED" => WebhooksPublicUpdateRequestEventType.QueueItemCompleted,
                "QUEUE_ITEM_NEW" => WebhooksPublicUpdateRequestEventType.QueueItemNew,
                "QUEUE_ITEM_REJECTED" => WebhooksPublicUpdateRequestEventType.QueueItemRejected,
                _ => null,
            };
        }
    }
}
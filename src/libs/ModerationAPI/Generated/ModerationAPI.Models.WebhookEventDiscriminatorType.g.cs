
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public enum WebhookEventDiscriminatorType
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
        QueueItemNew,
        /// <summary>
        ///
        /// </summary>
        QueueItemRejected,
        /// <summary>
        ///
        /// </summary>
        QueueItemResolved,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class WebhookEventDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WebhookEventDiscriminatorType value)
        {
            return value switch
            {
                WebhookEventDiscriminatorType.AuthorAction => "author.action",
                WebhookEventDiscriminatorType.AuthorBlocked => "author.blocked",
                WebhookEventDiscriminatorType.AuthorSuspended => "author.suspended",
                WebhookEventDiscriminatorType.AuthorTrustLevelChanged => "author.trust_level_changed",
                WebhookEventDiscriminatorType.AuthorUnblocked => "author.unblocked",
                WebhookEventDiscriminatorType.AuthorUpdated => "author.updated",
                WebhookEventDiscriminatorType.BrandBlocked => "brand.blocked",
                WebhookEventDiscriminatorType.BrandEnabled => "brand.enabled",
                WebhookEventDiscriminatorType.CampaignNewBrandName => "campaign.new_brand_name",
                WebhookEventDiscriminatorType.CampaignNewWebsite => "campaign.new_website",
                WebhookEventDiscriminatorType.CampaignPaused => "campaign.paused",
                WebhookEventDiscriminatorType.CampaignResumed => "campaign.resumed",
                WebhookEventDiscriminatorType.CampaignClusterAllowed => "campaign_cluster.allowed",
                WebhookEventDiscriminatorType.CampaignClusterNew => "campaign_cluster.new",
                WebhookEventDiscriminatorType.CampaignClusterRejected => "campaign_cluster.rejected",
                WebhookEventDiscriminatorType.ContentAllowed => "content.allowed",
                WebhookEventDiscriminatorType.ContentRejected => "content.rejected",
                WebhookEventDiscriminatorType.QueueItemAction => "queue_item.action",
                WebhookEventDiscriminatorType.QueueItemAllowed => "queue_item.allowed",
                WebhookEventDiscriminatorType.QueueItemNew => "queue_item.new",
                WebhookEventDiscriminatorType.QueueItemRejected => "queue_item.rejected",
                WebhookEventDiscriminatorType.QueueItemResolved => "queue_item.resolved",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WebhookEventDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "author.action" => WebhookEventDiscriminatorType.AuthorAction,
                "author.blocked" => WebhookEventDiscriminatorType.AuthorBlocked,
                "author.suspended" => WebhookEventDiscriminatorType.AuthorSuspended,
                "author.trust_level_changed" => WebhookEventDiscriminatorType.AuthorTrustLevelChanged,
                "author.unblocked" => WebhookEventDiscriminatorType.AuthorUnblocked,
                "author.updated" => WebhookEventDiscriminatorType.AuthorUpdated,
                "brand.blocked" => WebhookEventDiscriminatorType.BrandBlocked,
                "brand.enabled" => WebhookEventDiscriminatorType.BrandEnabled,
                "campaign.new_brand_name" => WebhookEventDiscriminatorType.CampaignNewBrandName,
                "campaign.new_website" => WebhookEventDiscriminatorType.CampaignNewWebsite,
                "campaign.paused" => WebhookEventDiscriminatorType.CampaignPaused,
                "campaign.resumed" => WebhookEventDiscriminatorType.CampaignResumed,
                "campaign_cluster.allowed" => WebhookEventDiscriminatorType.CampaignClusterAllowed,
                "campaign_cluster.new" => WebhookEventDiscriminatorType.CampaignClusterNew,
                "campaign_cluster.rejected" => WebhookEventDiscriminatorType.CampaignClusterRejected,
                "content.allowed" => WebhookEventDiscriminatorType.ContentAllowed,
                "content.rejected" => WebhookEventDiscriminatorType.ContentRejected,
                "queue_item.action" => WebhookEventDiscriminatorType.QueueItemAction,
                "queue_item.allowed" => WebhookEventDiscriminatorType.QueueItemAllowed,
                "queue_item.new" => WebhookEventDiscriminatorType.QueueItemNew,
                "queue_item.rejected" => WebhookEventDiscriminatorType.QueueItemRejected,
                "queue_item.resolved" => WebhookEventDiscriminatorType.QueueItemResolved,
                _ => null,
            };
        }
    }
}
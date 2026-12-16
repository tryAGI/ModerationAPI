#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace ModerationAPI.JsonConverters
{
    /// <inheritdoc />
    public class WebhookEventJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::ModerationAPI.WebhookEvent>
    {
        /// <inheritdoc />
        public override global::ModerationAPI.WebhookEvent Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.WebhookEventDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.WebhookEventDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.WebhookEventDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::ModerationAPI.AuthorBlockedEvent? authorBlocked = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.AuthorBlocked)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorBlockedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorBlockedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.AuthorBlockedEvent)}");
                authorBlocked = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.AuthorUnblockedEvent? authorUnblocked = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.AuthorUnblocked)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorUnblockedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorUnblockedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.AuthorUnblockedEvent)}");
                authorUnblocked = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.AuthorSuspendedEvent? authorSuspended = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.AuthorSuspended)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorSuspendedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorSuspendedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.AuthorSuspendedEvent)}");
                authorSuspended = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.AuthorUpdatedEvent? authorUpdated = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.AuthorUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorUpdatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorUpdatedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.AuthorUpdatedEvent)}");
                authorUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.AuthorTrustLevelChangedEvent? authorTrustLevelChanged = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.AuthorTrustLevelChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorTrustLevelChangedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorTrustLevelChangedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.AuthorTrustLevelChangedEvent)}");
                authorTrustLevelChanged = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.AuthorActionEvent? authorAction = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.AuthorAction)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorActionEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorActionEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.AuthorActionEvent)}");
                authorAction = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.QueueItemNewEvent? queueItemNew = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.QueueItemNew)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.QueueItemNewEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.QueueItemNewEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.QueueItemNewEvent)}");
                queueItemNew = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.ContentRejectedEvent? contentRejected = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.ContentRejected)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.ContentRejectedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.ContentRejectedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.ContentRejectedEvent)}");
                contentRejected = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.ContentAllowedEvent? contentAllowed = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.ContentAllowed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.ContentAllowedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.ContentAllowedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.ContentAllowedEvent)}");
                contentAllowed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.QueueItemCompletedEvent? queueItemResolved = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.QueueItemResolved)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.QueueItemCompletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.QueueItemCompletedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.QueueItemCompletedEvent)}");
                queueItemResolved = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.QueueItemActionEvent? queueItemAction = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.QueueItemAction)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.QueueItemActionEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.QueueItemActionEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.QueueItemActionEvent)}");
                queueItemAction = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.QueueItemRejectedEvent? queueItemRejected = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.QueueItemRejected)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.QueueItemRejectedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.QueueItemRejectedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.QueueItemRejectedEvent)}");
                queueItemRejected = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.QueueItemAllowedEvent? queueItemAllowed = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.QueueItemAllowed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.QueueItemAllowedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.QueueItemAllowedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.QueueItemAllowedEvent)}");
                queueItemAllowed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.CampaignPausedEvent? campaignPaused = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.CampaignPaused)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignPausedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignPausedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.CampaignPausedEvent)}");
                campaignPaused = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.CampaignResumedEvent? campaignResumed = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.CampaignResumed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignResumedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignResumedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.CampaignResumedEvent)}");
                campaignResumed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.BrandBlockedEvent? brandBlocked = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.BrandBlocked)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.BrandBlockedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.BrandBlockedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.BrandBlockedEvent)}");
                brandBlocked = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.BrandEnabledEvent? brandEnabled = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.BrandEnabled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.BrandEnabledEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.BrandEnabledEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.BrandEnabledEvent)}");
                brandEnabled = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.CampaignClusterNewEvent? campaignClusterNew = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.CampaignClusterNew)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignClusterNewEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignClusterNewEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.CampaignClusterNewEvent)}");
                campaignClusterNew = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.CampaignClusterAllowedEvent? campaignClusterAllowed = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.CampaignClusterAllowed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignClusterAllowedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignClusterAllowedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.CampaignClusterAllowedEvent)}");
                campaignClusterAllowed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.CampaignClusterRejectedEvent? campaignClusterRejected = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.CampaignClusterRejected)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignClusterRejectedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignClusterRejectedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.CampaignClusterRejectedEvent)}");
                campaignClusterRejected = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.CampaignNewBrandNameEvent? campaignNewBrandName = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.CampaignNewBrandName)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignNewBrandNameEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignNewBrandNameEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.CampaignNewBrandNameEvent)}");
                campaignNewBrandName = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::ModerationAPI.CampaignNewWebsiteEvent? campaignNewWebsite = default;
            if (discriminator?.Type == global::ModerationAPI.WebhookEventDiscriminatorType.CampaignNewWebsite)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignNewWebsiteEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignNewWebsiteEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::ModerationAPI.CampaignNewWebsiteEvent)}");
                campaignNewWebsite = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::ModerationAPI.WebhookEvent(
                discriminator?.Type,
                authorBlocked,

                authorUnblocked,

                authorSuspended,

                authorUpdated,

                authorTrustLevelChanged,

                authorAction,

                queueItemNew,

                contentRejected,

                contentAllowed,

                queueItemResolved,

                queueItemAction,

                queueItemRejected,

                queueItemAllowed,

                campaignPaused,

                campaignResumed,

                brandBlocked,

                brandEnabled,

                campaignClusterNew,

                campaignClusterAllowed,

                campaignClusterRejected,

                campaignNewBrandName,

                campaignNewWebsite
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::ModerationAPI.WebhookEvent value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsAuthorBlocked)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorBlockedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorBlockedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.AuthorBlockedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAuthorBlocked(), typeInfo);
            }
            else if (value.IsAuthorUnblocked)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorUnblockedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorUnblockedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.AuthorUnblockedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAuthorUnblocked(), typeInfo);
            }
            else if (value.IsAuthorSuspended)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorSuspendedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorSuspendedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.AuthorSuspendedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAuthorSuspended(), typeInfo);
            }
            else if (value.IsAuthorUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorUpdatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorUpdatedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.AuthorUpdatedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAuthorUpdated(), typeInfo);
            }
            else if (value.IsAuthorTrustLevelChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorTrustLevelChangedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorTrustLevelChangedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.AuthorTrustLevelChangedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAuthorTrustLevelChanged(), typeInfo);
            }
            else if (value.IsAuthorAction)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.AuthorActionEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.AuthorActionEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.AuthorActionEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAuthorAction(), typeInfo);
            }
            else if (value.IsQueueItemNew)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.QueueItemNewEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.QueueItemNewEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.QueueItemNewEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickQueueItemNew(), typeInfo);
            }
            else if (value.IsContentRejected)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.ContentRejectedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.ContentRejectedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.ContentRejectedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickContentRejected(), typeInfo);
            }
            else if (value.IsContentAllowed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.ContentAllowedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.ContentAllowedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.ContentAllowedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickContentAllowed(), typeInfo);
            }
            else if (value.IsQueueItemResolved)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.QueueItemCompletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.QueueItemCompletedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.QueueItemCompletedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickQueueItemResolved(), typeInfo);
            }
            else if (value.IsQueueItemAction)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.QueueItemActionEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.QueueItemActionEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.QueueItemActionEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickQueueItemAction(), typeInfo);
            }
            else if (value.IsQueueItemRejected)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.QueueItemRejectedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.QueueItemRejectedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.QueueItemRejectedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickQueueItemRejected(), typeInfo);
            }
            else if (value.IsQueueItemAllowed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.QueueItemAllowedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.QueueItemAllowedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.QueueItemAllowedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickQueueItemAllowed(), typeInfo);
            }
            else if (value.IsCampaignPaused)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignPausedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignPausedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.CampaignPausedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCampaignPaused(), typeInfo);
            }
            else if (value.IsCampaignResumed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignResumedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignResumedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.CampaignResumedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCampaignResumed(), typeInfo);
            }
            else if (value.IsBrandBlocked)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.BrandBlockedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.BrandBlockedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.BrandBlockedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBrandBlocked(), typeInfo);
            }
            else if (value.IsBrandEnabled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.BrandEnabledEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.BrandEnabledEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.BrandEnabledEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBrandEnabled(), typeInfo);
            }
            else if (value.IsCampaignClusterNew)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignClusterNewEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignClusterNewEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.CampaignClusterNewEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCampaignClusterNew(), typeInfo);
            }
            else if (value.IsCampaignClusterAllowed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignClusterAllowedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignClusterAllowedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.CampaignClusterAllowedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCampaignClusterAllowed(), typeInfo);
            }
            else if (value.IsCampaignClusterRejected)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignClusterRejectedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignClusterRejectedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.CampaignClusterRejectedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCampaignClusterRejected(), typeInfo);
            }
            else if (value.IsCampaignNewBrandName)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignNewBrandNameEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignNewBrandNameEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.CampaignNewBrandNameEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCampaignNewBrandName(), typeInfo);
            }
            else if (value.IsCampaignNewWebsite)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::ModerationAPI.CampaignNewWebsiteEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::ModerationAPI.CampaignNewWebsiteEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::ModerationAPI.CampaignNewWebsiteEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCampaignNewWebsite(), typeInfo);
            }
        }
    }
}
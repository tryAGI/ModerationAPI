#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// Discriminated union of every v2 webhook event. Switch on `type` to narrow to a specific event shape.
    /// </summary>
    public readonly partial struct WebhookEvent : global::System.IEquatable<WebhookEvent>
    {
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhookEventDiscriminatorType? Type { get; }

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"author.blocked","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"act_block_123","key":"block","name":"Block author","value":null,"created_at":"2026-05-08T12:38:00.000Z","moderator":{"id":"user_2abc","name":"Alex Moderator","email":"alex@example.com"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"blocked","trust_level":{"level":-1,"manual":false},"block":{"until":null,"reason":"Repeated spam violations"},"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.AuthorBlockedEvent? AuthorBlocked { get; init; }
#else
        public global::ModerationAPI.AuthorBlockedEvent? AuthorBlocked { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AuthorBlocked))]
#endif
        public bool IsAuthorBlocked => AuthorBlocked != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAuthorBlocked(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.AuthorBlockedEvent? value)
        {
            value = AuthorBlocked;
            return IsAuthorBlocked;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorBlockedEvent PickAuthorBlocked() => AuthorBlocked is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AuthorBlocked' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"author.unblocked","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"act_unblock_789","key":"auto_unblock","name":"Auto unblock","value":null,"created_at":"2026-05-09T12:39:00.000Z","moderator":{"id":"user_2abc","name":"Alex Moderator","email":"alex@example.com"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"enabled","trust_level":{"level":0,"manual":false},"block":null,"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.AuthorUnblockedEvent? AuthorUnblocked { get; init; }
#else
        public global::ModerationAPI.AuthorUnblockedEvent? AuthorUnblocked { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AuthorUnblocked))]
#endif
        public bool IsAuthorUnblocked => AuthorUnblocked != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAuthorUnblocked(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.AuthorUnblockedEvent? value)
        {
            value = AuthorUnblocked;
            return IsAuthorUnblocked;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorUnblockedEvent PickAuthorUnblocked() => AuthorUnblocked is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AuthorUnblocked' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"author.suspended","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"act_suspend_456","key":"suspend_24h","name":"Suspend (24h)","value":"24h","created_at":"2026-05-08T12:39:00.000Z","moderator":{"id":"user_2abc","name":"Alex Moderator","email":"alex@example.com"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"suspended","trust_level":{"level":0,"manual":false},"block":{"until":1746878400000,"reason":"Cooling-off period"},"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.AuthorSuspendedEvent? AuthorSuspended { get; init; }
#else
        public global::ModerationAPI.AuthorSuspendedEvent? AuthorSuspended { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AuthorSuspended))]
#endif
        public bool IsAuthorSuspended => AuthorSuspended != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAuthorSuspended(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.AuthorSuspendedEvent? value)
        {
            value = AuthorSuspended;
            return IsAuthorSuspended;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorSuspendedEvent PickAuthorSuspended() => AuthorSuspended is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AuthorSuspended' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"author.updated","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"enabled","trust_level":{"level":1,"manual":false},"block":null,"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.AuthorUpdatedEvent? AuthorUpdated { get; init; }
#else
        public global::ModerationAPI.AuthorUpdatedEvent? AuthorUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AuthorUpdated))]
#endif
        public bool IsAuthorUpdated => AuthorUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAuthorUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.AuthorUpdatedEvent? value)
        {
            value = AuthorUpdated;
            return IsAuthorUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorUpdatedEvent PickAuthorUpdated() => AuthorUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AuthorUpdated' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"author.trust_level_changed","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"enabled","trust_level":{"level":3,"manual":true},"block":null,"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.AuthorTrustLevelChangedEvent? AuthorTrustLevelChanged { get; init; }
#else
        public global::ModerationAPI.AuthorTrustLevelChangedEvent? AuthorTrustLevelChanged { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AuthorTrustLevelChanged))]
#endif
        public bool IsAuthorTrustLevelChanged => AuthorTrustLevelChanged != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAuthorTrustLevelChanged(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.AuthorTrustLevelChangedEvent? value)
        {
            value = AuthorTrustLevelChanged;
            return IsAuthorTrustLevelChanged;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorTrustLevelChangedEvent PickAuthorTrustLevelChanged() => AuthorTrustLevelChanged is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AuthorTrustLevelChanged' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"author.action","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"act_warn_111","key":"send_warning","name":"Send warning email","value":"violation_notice","created_at":"2026-05-08T12:42:00.000Z","moderator":{"id":"user_2abc","name":"Alex Moderator","email":"alex@example.com"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"enabled","trust_level":{"level":1,"manual":false},"block":null,"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.AuthorActionEvent? AuthorAction { get; init; }
#else
        public global::ModerationAPI.AuthorActionEvent? AuthorAction { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AuthorAction))]
#endif
        public bool IsAuthorAction => AuthorAction != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAuthorAction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.AuthorActionEvent? value)
        {
            value = AuthorAction;
            return IsAuthorAction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorActionEvent PickAuthorAction() => AuthorAction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AuthorAction' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"queue_item.new","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"item":{"id":"item_xyz789","flagged":true,"labels":[{"label":"classifier/spam","score":0.94,"flagged":true,"manual":false}],"severity":0.89,"flagged_fields":[],"language":"en","content":{"type":"text","text":"Buy crypto now!"},"timestamp":"2026-05-08T12:34:56.789Z","metadata":null,"client_action":null,"conversation_id":null,"author_id":"user-555","channel_key":null,"meta_type":"comment"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"enabled","trust_level":{"level":1,"manual":false},"block":null,"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}},"queue":{"id":"que_abc123"}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.QueueItemNewEvent? QueueItemNew { get; init; }
#else
        public global::ModerationAPI.QueueItemNewEvent? QueueItemNew { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(QueueItemNew))]
#endif
        public bool IsQueueItemNew => QueueItemNew != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickQueueItemNew(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.QueueItemNewEvent? value)
        {
            value = QueueItemNew;
            return IsQueueItemNew;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemNewEvent PickQueueItemNew() => QueueItemNew is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'QueueItemNew' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"content.rejected","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"item":{"id":"item_xyz789","flagged":true,"labels":[{"label":"classifier/spam","score":0.94,"flagged":true,"manual":false}],"severity":0.89,"flagged_fields":[],"language":"en","content":{"type":"text","text":"Buy crypto now!"},"timestamp":"2026-05-08T12:34:56.789Z","metadata":null,"client_action":null,"conversation_id":null,"author_id":"user-555","channel_key":null,"meta_type":"comment"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"enabled","trust_level":{"level":1,"manual":false},"block":null,"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.ContentRejectedEvent? ContentRejected { get; init; }
#else
        public global::ModerationAPI.ContentRejectedEvent? ContentRejected { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ContentRejected))]
#endif
        public bool IsContentRejected => ContentRejected != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickContentRejected(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.ContentRejectedEvent? value)
        {
            value = ContentRejected;
            return IsContentRejected;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ContentRejectedEvent PickContentRejected() => ContentRejected is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ContentRejected' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"content.allowed","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"item":{"id":"item_xyz790","flagged":false,"labels":[],"severity":0,"flagged_fields":[],"language":"en","content":{"type":"text","text":"Buy crypto now!"},"timestamp":"2026-05-08T12:34:56.789Z","metadata":null,"client_action":null,"conversation_id":null,"author_id":"user-555","channel_key":null,"meta_type":"comment"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"enabled","trust_level":{"level":1,"manual":false},"block":null,"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.ContentAllowedEvent? ContentAllowed { get; init; }
#else
        public global::ModerationAPI.ContentAllowedEvent? ContentAllowed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ContentAllowed))]
#endif
        public bool IsContentAllowed => ContentAllowed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickContentAllowed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.ContentAllowedEvent? value)
        {
            value = ContentAllowed;
            return IsContentAllowed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ContentAllowedEvent PickContentAllowed() => ContentAllowed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ContentAllowed' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"queue_item.resolved","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"item":{"id":"item_xyz789","flagged":true,"labels":[{"label":"classifier/spam","score":0.94,"flagged":true,"manual":false}],"severity":0.89,"flagged_fields":[],"language":"en","content":{"type":"text","text":"Buy crypto now!"},"timestamp":"2026-05-08T12:34:56.789Z","metadata":null,"client_action":null,"conversation_id":null,"author_id":"user-555","channel_key":null,"meta_type":"comment"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"blocked","trust_level":{"level":-1,"manual":false},"block":{"until":null,"reason":"Repeated spam violations"},"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}},"queue":{"id":"que_abc123"},"moderator":{"id":"user_2abc","name":"Alex Moderator","email":"alex@example.com"}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.QueueItemCompletedEvent? QueueItemResolved { get; init; }
#else
        public global::ModerationAPI.QueueItemCompletedEvent? QueueItemResolved { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(QueueItemResolved))]
#endif
        public bool IsQueueItemResolved => QueueItemResolved != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickQueueItemResolved(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.QueueItemCompletedEvent? value)
        {
            value = QueueItemResolved;
            return IsQueueItemResolved;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemCompletedEvent PickQueueItemResolved() => QueueItemResolved is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'QueueItemResolved' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"queue_item.action","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"act_99999","key":"shadow_ban","name":"Shadow ban","value":"24h","created_at":"2026-05-08T12:36:00.000Z","moderator":{"id":"user_2abc","name":"Alex Moderator","email":"alex@example.com"},"queue":{"id":"que_abc123"},"item":{"id":"item_xyz791","flagged":true,"labels":[{"label":"classifier/spam","score":0.94,"flagged":true,"manual":false}],"severity":0.89,"flagged_fields":[],"language":"en","content":{"type":"text","text":"Buy crypto now!"},"timestamp":"2026-05-08T12:34:56.789Z","metadata":null,"client_action":null,"conversation_id":null,"author_id":"user-555","channel_key":null,"meta_type":"comment"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"enabled","trust_level":{"level":1,"manual":false},"block":null,"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.QueueItemActionEvent? QueueItemAction { get; init; }
#else
        public global::ModerationAPI.QueueItemActionEvent? QueueItemAction { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(QueueItemAction))]
#endif
        public bool IsQueueItemAction => QueueItemAction != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickQueueItemAction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.QueueItemActionEvent? value)
        {
            value = QueueItemAction;
            return IsQueueItemAction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemActionEvent PickQueueItemAction() => QueueItemAction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'QueueItemAction' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"queue_item.rejected","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"act_67890","key":"reject","name":"Reject","value":"spam","created_at":"2026-05-08T12:34:56.789Z","moderator":{"id":"user_2abc","name":"Alex Moderator","email":"alex@example.com"},"queue":{"id":"que_abc123"},"item":{"id":"item_xyz789","flagged":true,"labels":[{"label":"classifier/spam","score":0.94,"flagged":true,"manual":false}],"severity":0.89,"flagged_fields":[],"language":"en","content":{"type":"text","text":"Buy crypto now!"},"timestamp":"2026-05-08T12:34:56.789Z","metadata":null,"client_action":null,"conversation_id":null,"author_id":"user-555","channel_key":null,"meta_type":"comment"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"enabled","trust_level":{"level":1,"manual":false},"block":null,"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.QueueItemRejectedEvent? QueueItemRejected { get; init; }
#else
        public global::ModerationAPI.QueueItemRejectedEvent? QueueItemRejected { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(QueueItemRejected))]
#endif
        public bool IsQueueItemRejected => QueueItemRejected != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickQueueItemRejected(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.QueueItemRejectedEvent? value)
        {
            value = QueueItemRejected;
            return IsQueueItemRejected;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemRejectedEvent PickQueueItemRejected() => QueueItemRejected is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'QueueItemRejected' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"queue_item.allowed","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"act_11111","key":"allow","name":"Allow","value":null,"created_at":"2026-05-08T12:35:10.123Z","moderator":{"id":"user_2abc","name":"Alex Moderator","email":"alex@example.com"},"queue":{"id":"que_abc123"},"item":{"id":"item_xyz790","flagged":false,"labels":[],"severity":0,"flagged_fields":[],"language":"en","content":{"type":"text","text":"Buy crypto now!"},"timestamp":"2026-05-08T12:34:56.789Z","metadata":null,"client_action":null,"conversation_id":null,"author_id":"user-555","channel_key":null,"meta_type":"comment"},"author":{"id":"auth_555","external_id":"user-555","profile_picture":null,"external_link":null,"name":"Jane Doe","email":"jane@example.com","company":null,"first_seen":1746792000000,"last_seen":1746792000000,"last_incident":null,"status":"enabled","trust_level":{"level":1,"manual":false},"block":null,"risk_evaluation":null,"metrics":{"total_content":42,"flagged_content":7,"average_sentiment":-0.1},"metadata":{}}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.QueueItemAllowedEvent? QueueItemAllowed { get; init; }
#else
        public global::ModerationAPI.QueueItemAllowedEvent? QueueItemAllowed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(QueueItemAllowed))]
#endif
        public bool IsQueueItemAllowed => QueueItemAllowed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickQueueItemAllowed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.QueueItemAllowedEvent? value)
        {
            value = QueueItemAllowed;
            return IsQueueItemAllowed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemAllowedEvent PickQueueItemAllowed() => QueueItemAllowed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'QueueItemAllowed' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"campaign.paused","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"CD4MK7R","brandId":"BX2PL9Q","accountId":"acct_123","subAccountId":null,"name":"Appointment reminders","useCases":["CUSTOMER_CARE"],"description":"Appointment reminders for patients of Marlowe Dental Care.","registeredBrandNames":["Marlowe Dental Care"],"websites":["marlowedental.example"],"sampleMessages":["Marlowe Dental Care: your appointment is tomorrow at 10:00. Reply STOP to opt out."],"declared":{"links":true,"phoneNumbers":false,"lending":false,"ageGated":false},"status":"paused","createdAt":"2026-11-01T09:00:00.000Z","updatedAt":"2026-11-30T12:00:00.000Z"}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.CampaignPausedEvent? CampaignPaused { get; init; }
#else
        public global::ModerationAPI.CampaignPausedEvent? CampaignPaused { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignPaused))]
#endif
        public bool IsCampaignPaused => CampaignPaused != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignPaused(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.CampaignPausedEvent? value)
        {
            value = CampaignPaused;
            return IsCampaignPaused;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignPausedEvent PickCampaignPaused() => CampaignPaused is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignPaused' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"campaign.resumed","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"CD4MK7R","brandId":"BX2PL9Q","accountId":"acct_123","subAccountId":null,"name":"Appointment reminders","useCases":["CUSTOMER_CARE"],"description":"Appointment reminders for patients of Marlowe Dental Care.","registeredBrandNames":["Marlowe Dental Care"],"websites":["marlowedental.example"],"sampleMessages":["Marlowe Dental Care: your appointment is tomorrow at 10:00. Reply STOP to opt out."],"declared":{"links":true,"phoneNumbers":false,"lending":false,"ageGated":false},"status":"active","createdAt":"2026-11-01T09:00:00.000Z","updatedAt":"2026-11-20T09:00:00.000Z"}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.CampaignResumedEvent? CampaignResumed { get; init; }
#else
        public global::ModerationAPI.CampaignResumedEvent? CampaignResumed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignResumed))]
#endif
        public bool IsCampaignResumed => CampaignResumed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignResumed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.CampaignResumedEvent? value)
        {
            value = CampaignResumed;
            return IsCampaignResumed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignResumedEvent PickCampaignResumed() => CampaignResumed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignResumed' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"brand.blocked","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"BX2PL9Q","name":"Marlowe Dental Care","status":"blocked","createdAt":"2026-11-01T09:00:00.000Z","updatedAt":"2026-11-30T12:00:00.000Z"}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.BrandBlockedEvent? BrandBlocked { get; init; }
#else
        public global::ModerationAPI.BrandBlockedEvent? BrandBlocked { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BrandBlocked))]
#endif
        public bool IsBrandBlocked => BrandBlocked != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBrandBlocked(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.BrandBlockedEvent? value)
        {
            value = BrandBlocked;
            return IsBrandBlocked;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BrandBlockedEvent PickBrandBlocked() => BrandBlocked is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BrandBlocked' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"brand.enabled","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"id":"BX2PL9Q","name":"Marlowe Dental Care","status":"enabled","createdAt":"2026-11-01T09:00:00.000Z","updatedAt":"2026-11-30T12:00:00.000Z"}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.BrandEnabledEvent? BrandEnabled { get; init; }
#else
        public global::ModerationAPI.BrandEnabledEvent? BrandEnabled { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BrandEnabled))]
#endif
        public bool IsBrandEnabled => BrandEnabled != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBrandEnabled(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.BrandEnabledEvent? value)
        {
            value = BrandEnabled;
            return IsBrandEnabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BrandEnabledEvent PickBrandEnabled() => BrandEnabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BrandEnabled' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"campaign_cluster.new","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"cluster":{"id":"clu_8f2k1m","status":"pending","purpose":{"verdict":"off_purpose","reason":"The messages offer cash loans, not appointment reminders."},"examples":["Get up to $5,000 today with Quickbridge Cash. Apply: quickbridge-cash.example"],"created_at":"2026-11-30T11:40:00.000Z"},"campaign":{"id":"CD4MK7R","brandId":"BX2PL9Q","accountId":"acct_123","subAccountId":null,"name":"Appointment reminders","useCases":["CUSTOMER_CARE"],"description":"Appointment reminders for patients of Marlowe Dental Care.","registeredBrandNames":["Marlowe Dental Care"],"websites":["marlowedental.example"],"sampleMessages":["Marlowe Dental Care: your appointment is tomorrow at 10:00. Reply STOP to opt out."],"declared":{"links":true,"phoneNumbers":false,"lending":false,"ageGated":false},"status":"active","createdAt":"2026-11-01T09:00:00.000Z","updatedAt":"2026-11-20T09:00:00.000Z"}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.CampaignClusterNewEvent? CampaignClusterNew { get; init; }
#else
        public global::ModerationAPI.CampaignClusterNewEvent? CampaignClusterNew { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignClusterNew))]
#endif
        public bool IsCampaignClusterNew => CampaignClusterNew != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignClusterNew(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.CampaignClusterNewEvent? value)
        {
            value = CampaignClusterNew;
            return IsCampaignClusterNew;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterNewEvent PickCampaignClusterNew() => CampaignClusterNew is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignClusterNew' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"campaign_cluster.allowed","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"cluster":{"id":"clu_8f2k1m","status":"allowed","purpose":{"verdict":"off_purpose","reason":"The messages offer cash loans, not appointment reminders."},"examples":["Get up to $5,000 today with Quickbridge Cash. Apply: quickbridge-cash.example"],"created_at":"2026-11-30T11:40:00.000Z"},"campaign":{"id":"CD4MK7R","brandId":"BX2PL9Q","accountId":"acct_123","subAccountId":null,"name":"Appointment reminders","useCases":["CUSTOMER_CARE"],"description":"Appointment reminders for patients of Marlowe Dental Care.","registeredBrandNames":["Marlowe Dental Care"],"websites":["marlowedental.example"],"sampleMessages":["Marlowe Dental Care: your appointment is tomorrow at 10:00. Reply STOP to opt out."],"declared":{"links":true,"phoneNumbers":false,"lending":false,"ageGated":false},"status":"active","createdAt":"2026-11-01T09:00:00.000Z","updatedAt":"2026-11-20T09:00:00.000Z"}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.CampaignClusterAllowedEvent? CampaignClusterAllowed { get; init; }
#else
        public global::ModerationAPI.CampaignClusterAllowedEvent? CampaignClusterAllowed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignClusterAllowed))]
#endif
        public bool IsCampaignClusterAllowed => CampaignClusterAllowed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignClusterAllowed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.CampaignClusterAllowedEvent? value)
        {
            value = CampaignClusterAllowed;
            return IsCampaignClusterAllowed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterAllowedEvent PickCampaignClusterAllowed() => CampaignClusterAllowed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignClusterAllowed' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"campaign_cluster.rejected","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"cluster":{"id":"clu_8f2k1m","status":"rejected","purpose":{"verdict":"off_purpose","reason":"The messages offer cash loans, not appointment reminders."},"examples":["Get up to $5,000 today with Quickbridge Cash. Apply: quickbridge-cash.example"],"created_at":"2026-11-30T11:40:00.000Z"},"campaign":{"id":"CD4MK7R","brandId":"BX2PL9Q","accountId":"acct_123","subAccountId":null,"name":"Appointment reminders","useCases":["CUSTOMER_CARE"],"description":"Appointment reminders for patients of Marlowe Dental Care.","registeredBrandNames":["Marlowe Dental Care"],"websites":["marlowedental.example"],"sampleMessages":["Marlowe Dental Care: your appointment is tomorrow at 10:00. Reply STOP to opt out."],"declared":{"links":true,"phoneNumbers":false,"lending":false,"ageGated":false},"status":"active","createdAt":"2026-11-01T09:00:00.000Z","updatedAt":"2026-11-20T09:00:00.000Z"}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.CampaignClusterRejectedEvent? CampaignClusterRejected { get; init; }
#else
        public global::ModerationAPI.CampaignClusterRejectedEvent? CampaignClusterRejected { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignClusterRejected))]
#endif
        public bool IsCampaignClusterRejected => CampaignClusterRejected != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignClusterRejected(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.CampaignClusterRejectedEvent? value)
        {
            value = CampaignClusterRejected;
            return IsCampaignClusterRejected;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterRejectedEvent PickCampaignClusterRejected() => CampaignClusterRejected is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignClusterRejected' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"campaign.new_brand_name","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"brand_name":"Marlowe Smile Studio","match":"similar","campaign":{"id":"CD4MK7R","brandId":"BX2PL9Q","accountId":"acct_123","subAccountId":null,"name":"Appointment reminders","useCases":["CUSTOMER_CARE"],"description":"Appointment reminders for patients of Marlowe Dental Care.","registeredBrandNames":["Marlowe Dental Care"],"websites":["marlowedental.example"],"sampleMessages":["Marlowe Dental Care: your appointment is tomorrow at 10:00. Reply STOP to opt out."],"declared":{"links":true,"phoneNumbers":false,"lending":false,"ageGated":false},"status":"active","createdAt":"2026-11-01T09:00:00.000Z","updatedAt":"2026-11-20T09:00:00.000Z"}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.CampaignNewBrandNameEvent? CampaignNewBrandName { get; init; }
#else
        public global::ModerationAPI.CampaignNewBrandNameEvent? CampaignNewBrandName { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignNewBrandName))]
#endif
        public bool IsCampaignNewBrandName => CampaignNewBrandName != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignNewBrandName(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.CampaignNewBrandNameEvent? value)
        {
            value = CampaignNewBrandName;
            return IsCampaignNewBrandName;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignNewBrandNameEvent PickCampaignNewBrandName() => CampaignNewBrandName is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignNewBrandName' but the value was {ToString()}.");

        /// <summary>
        /// Example: {"id":"evt_clx9f2k0a0001abcd1234","type":"campaign.new_website","api_version":"v2","created":"2026-05-08T12:34:56.789Z","data":{"object":{"website":"quickbridge-cash.example","campaign":{"id":"CD4MK7R","brandId":"BX2PL9Q","accountId":"acct_123","subAccountId":null,"name":"Appointment reminders","useCases":["CUSTOMER_CARE"],"description":"Appointment reminders for patients of Marlowe Dental Care.","registeredBrandNames":["Marlowe Dental Care"],"websites":["marlowedental.example"],"sampleMessages":["Marlowe Dental Care: your appointment is tomorrow at 10:00. Reply STOP to opt out."],"declared":{"links":true,"phoneNumbers":false,"lending":false,"ageGated":false},"status":"active","createdAt":"2026-11-01T09:00:00.000Z","updatedAt":"2026-11-20T09:00:00.000Z"}}}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::ModerationAPI.CampaignNewWebsiteEvent? CampaignNewWebsite { get; init; }
#else
        public global::ModerationAPI.CampaignNewWebsiteEvent? CampaignNewWebsite { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignNewWebsite))]
#endif
        public bool IsCampaignNewWebsite => CampaignNewWebsite != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignNewWebsite(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::ModerationAPI.CampaignNewWebsiteEvent? value)
        {
            value = CampaignNewWebsite;
            return IsCampaignNewWebsite;
        }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignNewWebsiteEvent PickCampaignNewWebsite() => CampaignNewWebsite is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignNewWebsite' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.AuthorBlockedEvent value) => new WebhookEvent((global::ModerationAPI.AuthorBlockedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.AuthorBlockedEvent?(WebhookEvent @this) => @this.AuthorBlocked;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.AuthorBlockedEvent? value)
        {
            AuthorBlocked = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromAuthorBlocked(global::ModerationAPI.AuthorBlockedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.AuthorUnblockedEvent value) => new WebhookEvent((global::ModerationAPI.AuthorUnblockedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.AuthorUnblockedEvent?(WebhookEvent @this) => @this.AuthorUnblocked;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.AuthorUnblockedEvent? value)
        {
            AuthorUnblocked = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromAuthorUnblocked(global::ModerationAPI.AuthorUnblockedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.AuthorSuspendedEvent value) => new WebhookEvent((global::ModerationAPI.AuthorSuspendedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.AuthorSuspendedEvent?(WebhookEvent @this) => @this.AuthorSuspended;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.AuthorSuspendedEvent? value)
        {
            AuthorSuspended = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromAuthorSuspended(global::ModerationAPI.AuthorSuspendedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.AuthorUpdatedEvent value) => new WebhookEvent((global::ModerationAPI.AuthorUpdatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.AuthorUpdatedEvent?(WebhookEvent @this) => @this.AuthorUpdated;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.AuthorUpdatedEvent? value)
        {
            AuthorUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromAuthorUpdated(global::ModerationAPI.AuthorUpdatedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.AuthorTrustLevelChangedEvent value) => new WebhookEvent((global::ModerationAPI.AuthorTrustLevelChangedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.AuthorTrustLevelChangedEvent?(WebhookEvent @this) => @this.AuthorTrustLevelChanged;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.AuthorTrustLevelChangedEvent? value)
        {
            AuthorTrustLevelChanged = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromAuthorTrustLevelChanged(global::ModerationAPI.AuthorTrustLevelChangedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.AuthorActionEvent value) => new WebhookEvent((global::ModerationAPI.AuthorActionEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.AuthorActionEvent?(WebhookEvent @this) => @this.AuthorAction;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.AuthorActionEvent? value)
        {
            AuthorAction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromAuthorAction(global::ModerationAPI.AuthorActionEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.QueueItemNewEvent value) => new WebhookEvent((global::ModerationAPI.QueueItemNewEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.QueueItemNewEvent?(WebhookEvent @this) => @this.QueueItemNew;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.QueueItemNewEvent? value)
        {
            QueueItemNew = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromQueueItemNew(global::ModerationAPI.QueueItemNewEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.ContentRejectedEvent value) => new WebhookEvent((global::ModerationAPI.ContentRejectedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.ContentRejectedEvent?(WebhookEvent @this) => @this.ContentRejected;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.ContentRejectedEvent? value)
        {
            ContentRejected = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromContentRejected(global::ModerationAPI.ContentRejectedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.ContentAllowedEvent value) => new WebhookEvent((global::ModerationAPI.ContentAllowedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.ContentAllowedEvent?(WebhookEvent @this) => @this.ContentAllowed;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.ContentAllowedEvent? value)
        {
            ContentAllowed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromContentAllowed(global::ModerationAPI.ContentAllowedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.QueueItemCompletedEvent value) => new WebhookEvent((global::ModerationAPI.QueueItemCompletedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.QueueItemCompletedEvent?(WebhookEvent @this) => @this.QueueItemResolved;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.QueueItemCompletedEvent? value)
        {
            QueueItemResolved = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromQueueItemResolved(global::ModerationAPI.QueueItemCompletedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.QueueItemActionEvent value) => new WebhookEvent((global::ModerationAPI.QueueItemActionEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.QueueItemActionEvent?(WebhookEvent @this) => @this.QueueItemAction;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.QueueItemActionEvent? value)
        {
            QueueItemAction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromQueueItemAction(global::ModerationAPI.QueueItemActionEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.QueueItemRejectedEvent value) => new WebhookEvent((global::ModerationAPI.QueueItemRejectedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.QueueItemRejectedEvent?(WebhookEvent @this) => @this.QueueItemRejected;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.QueueItemRejectedEvent? value)
        {
            QueueItemRejected = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromQueueItemRejected(global::ModerationAPI.QueueItemRejectedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.QueueItemAllowedEvent value) => new WebhookEvent((global::ModerationAPI.QueueItemAllowedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.QueueItemAllowedEvent?(WebhookEvent @this) => @this.QueueItemAllowed;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.QueueItemAllowedEvent? value)
        {
            QueueItemAllowed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromQueueItemAllowed(global::ModerationAPI.QueueItemAllowedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.CampaignPausedEvent value) => new WebhookEvent((global::ModerationAPI.CampaignPausedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.CampaignPausedEvent?(WebhookEvent @this) => @this.CampaignPaused;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.CampaignPausedEvent? value)
        {
            CampaignPaused = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromCampaignPaused(global::ModerationAPI.CampaignPausedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.CampaignResumedEvent value) => new WebhookEvent((global::ModerationAPI.CampaignResumedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.CampaignResumedEvent?(WebhookEvent @this) => @this.CampaignResumed;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.CampaignResumedEvent? value)
        {
            CampaignResumed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromCampaignResumed(global::ModerationAPI.CampaignResumedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.BrandBlockedEvent value) => new WebhookEvent((global::ModerationAPI.BrandBlockedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.BrandBlockedEvent?(WebhookEvent @this) => @this.BrandBlocked;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.BrandBlockedEvent? value)
        {
            BrandBlocked = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromBrandBlocked(global::ModerationAPI.BrandBlockedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.BrandEnabledEvent value) => new WebhookEvent((global::ModerationAPI.BrandEnabledEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.BrandEnabledEvent?(WebhookEvent @this) => @this.BrandEnabled;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.BrandEnabledEvent? value)
        {
            BrandEnabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromBrandEnabled(global::ModerationAPI.BrandEnabledEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.CampaignClusterNewEvent value) => new WebhookEvent((global::ModerationAPI.CampaignClusterNewEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.CampaignClusterNewEvent?(WebhookEvent @this) => @this.CampaignClusterNew;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.CampaignClusterNewEvent? value)
        {
            CampaignClusterNew = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromCampaignClusterNew(global::ModerationAPI.CampaignClusterNewEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.CampaignClusterAllowedEvent value) => new WebhookEvent((global::ModerationAPI.CampaignClusterAllowedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.CampaignClusterAllowedEvent?(WebhookEvent @this) => @this.CampaignClusterAllowed;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.CampaignClusterAllowedEvent? value)
        {
            CampaignClusterAllowed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromCampaignClusterAllowed(global::ModerationAPI.CampaignClusterAllowedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.CampaignClusterRejectedEvent value) => new WebhookEvent((global::ModerationAPI.CampaignClusterRejectedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.CampaignClusterRejectedEvent?(WebhookEvent @this) => @this.CampaignClusterRejected;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.CampaignClusterRejectedEvent? value)
        {
            CampaignClusterRejected = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromCampaignClusterRejected(global::ModerationAPI.CampaignClusterRejectedEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.CampaignNewBrandNameEvent value) => new WebhookEvent((global::ModerationAPI.CampaignNewBrandNameEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.CampaignNewBrandNameEvent?(WebhookEvent @this) => @this.CampaignNewBrandName;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.CampaignNewBrandNameEvent? value)
        {
            CampaignNewBrandName = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromCampaignNewBrandName(global::ModerationAPI.CampaignNewBrandNameEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WebhookEvent(global::ModerationAPI.CampaignNewWebsiteEvent value) => new WebhookEvent((global::ModerationAPI.CampaignNewWebsiteEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::ModerationAPI.CampaignNewWebsiteEvent?(WebhookEvent @this) => @this.CampaignNewWebsite;

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(global::ModerationAPI.CampaignNewWebsiteEvent? value)
        {
            CampaignNewWebsite = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WebhookEvent FromCampaignNewWebsite(global::ModerationAPI.CampaignNewWebsiteEvent? value) => new WebhookEvent(value);

        /// <summary>
        ///
        /// </summary>
        public WebhookEvent(
            global::ModerationAPI.WebhookEventDiscriminatorType? type,
            global::ModerationAPI.AuthorBlockedEvent? authorBlocked,
            global::ModerationAPI.AuthorUnblockedEvent? authorUnblocked,
            global::ModerationAPI.AuthorSuspendedEvent? authorSuspended,
            global::ModerationAPI.AuthorUpdatedEvent? authorUpdated,
            global::ModerationAPI.AuthorTrustLevelChangedEvent? authorTrustLevelChanged,
            global::ModerationAPI.AuthorActionEvent? authorAction,
            global::ModerationAPI.QueueItemNewEvent? queueItemNew,
            global::ModerationAPI.ContentRejectedEvent? contentRejected,
            global::ModerationAPI.ContentAllowedEvent? contentAllowed,
            global::ModerationAPI.QueueItemCompletedEvent? queueItemResolved,
            global::ModerationAPI.QueueItemActionEvent? queueItemAction,
            global::ModerationAPI.QueueItemRejectedEvent? queueItemRejected,
            global::ModerationAPI.QueueItemAllowedEvent? queueItemAllowed,
            global::ModerationAPI.CampaignPausedEvent? campaignPaused,
            global::ModerationAPI.CampaignResumedEvent? campaignResumed,
            global::ModerationAPI.BrandBlockedEvent? brandBlocked,
            global::ModerationAPI.BrandEnabledEvent? brandEnabled,
            global::ModerationAPI.CampaignClusterNewEvent? campaignClusterNew,
            global::ModerationAPI.CampaignClusterAllowedEvent? campaignClusterAllowed,
            global::ModerationAPI.CampaignClusterRejectedEvent? campaignClusterRejected,
            global::ModerationAPI.CampaignNewBrandNameEvent? campaignNewBrandName,
            global::ModerationAPI.CampaignNewWebsiteEvent? campaignNewWebsite
            )
        {
            Type = type;

            AuthorBlocked = authorBlocked;
            AuthorUnblocked = authorUnblocked;
            AuthorSuspended = authorSuspended;
            AuthorUpdated = authorUpdated;
            AuthorTrustLevelChanged = authorTrustLevelChanged;
            AuthorAction = authorAction;
            QueueItemNew = queueItemNew;
            ContentRejected = contentRejected;
            ContentAllowed = contentAllowed;
            QueueItemResolved = queueItemResolved;
            QueueItemAction = queueItemAction;
            QueueItemRejected = queueItemRejected;
            QueueItemAllowed = queueItemAllowed;
            CampaignPaused = campaignPaused;
            CampaignResumed = campaignResumed;
            BrandBlocked = brandBlocked;
            BrandEnabled = brandEnabled;
            CampaignClusterNew = campaignClusterNew;
            CampaignClusterAllowed = campaignClusterAllowed;
            CampaignClusterRejected = campaignClusterRejected;
            CampaignNewBrandName = campaignNewBrandName;
            CampaignNewWebsite = campaignNewWebsite;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CampaignNewWebsite as object ??
            CampaignNewBrandName as object ??
            CampaignClusterRejected as object ??
            CampaignClusterAllowed as object ??
            CampaignClusterNew as object ??
            BrandEnabled as object ??
            BrandBlocked as object ??
            CampaignResumed as object ??
            CampaignPaused as object ??
            QueueItemAllowed as object ??
            QueueItemRejected as object ??
            QueueItemAction as object ??
            QueueItemResolved as object ??
            ContentAllowed as object ??
            ContentRejected as object ??
            QueueItemNew as object ??
            AuthorAction as object ??
            AuthorTrustLevelChanged as object ??
            AuthorUpdated as object ??
            AuthorSuspended as object ??
            AuthorUnblocked as object ??
            AuthorBlocked as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            AuthorBlocked?.ToString() ??
            AuthorUnblocked?.ToString() ??
            AuthorSuspended?.ToString() ??
            AuthorUpdated?.ToString() ??
            AuthorTrustLevelChanged?.ToString() ??
            AuthorAction?.ToString() ??
            QueueItemNew?.ToString() ??
            ContentRejected?.ToString() ??
            ContentAllowed?.ToString() ??
            QueueItemResolved?.ToString() ??
            QueueItemAction?.ToString() ??
            QueueItemRejected?.ToString() ??
            QueueItemAllowed?.ToString() ??
            CampaignPaused?.ToString() ??
            CampaignResumed?.ToString() ??
            BrandBlocked?.ToString() ??
            BrandEnabled?.ToString() ??
            CampaignClusterNew?.ToString() ??
            CampaignClusterAllowed?.ToString() ??
            CampaignClusterRejected?.ToString() ??
            CampaignNewBrandName?.ToString() ??
            CampaignNewWebsite?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && IsCampaignClusterRejected && !IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && IsCampaignNewBrandName && !IsCampaignNewWebsite || !IsAuthorBlocked && !IsAuthorUnblocked && !IsAuthorSuspended && !IsAuthorUpdated && !IsAuthorTrustLevelChanged && !IsAuthorAction && !IsQueueItemNew && !IsContentRejected && !IsContentAllowed && !IsQueueItemResolved && !IsQueueItemAction && !IsQueueItemRejected && !IsQueueItemAllowed && !IsCampaignPaused && !IsCampaignResumed && !IsBrandBlocked && !IsBrandEnabled && !IsCampaignClusterNew && !IsCampaignClusterAllowed && !IsCampaignClusterRejected && !IsCampaignNewBrandName && IsCampaignNewWebsite;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::ModerationAPI.AuthorBlockedEvent, TResult>? authorBlocked = null,
            global::System.Func<global::ModerationAPI.AuthorUnblockedEvent, TResult>? authorUnblocked = null,
            global::System.Func<global::ModerationAPI.AuthorSuspendedEvent, TResult>? authorSuspended = null,
            global::System.Func<global::ModerationAPI.AuthorUpdatedEvent, TResult>? authorUpdated = null,
            global::System.Func<global::ModerationAPI.AuthorTrustLevelChangedEvent, TResult>? authorTrustLevelChanged = null,
            global::System.Func<global::ModerationAPI.AuthorActionEvent, TResult>? authorAction = null,
            global::System.Func<global::ModerationAPI.QueueItemNewEvent, TResult>? queueItemNew = null,
            global::System.Func<global::ModerationAPI.ContentRejectedEvent, TResult>? contentRejected = null,
            global::System.Func<global::ModerationAPI.ContentAllowedEvent, TResult>? contentAllowed = null,
            global::System.Func<global::ModerationAPI.QueueItemCompletedEvent, TResult>? queueItemResolved = null,
            global::System.Func<global::ModerationAPI.QueueItemActionEvent, TResult>? queueItemAction = null,
            global::System.Func<global::ModerationAPI.QueueItemRejectedEvent, TResult>? queueItemRejected = null,
            global::System.Func<global::ModerationAPI.QueueItemAllowedEvent, TResult>? queueItemAllowed = null,
            global::System.Func<global::ModerationAPI.CampaignPausedEvent, TResult>? campaignPaused = null,
            global::System.Func<global::ModerationAPI.CampaignResumedEvent, TResult>? campaignResumed = null,
            global::System.Func<global::ModerationAPI.BrandBlockedEvent, TResult>? brandBlocked = null,
            global::System.Func<global::ModerationAPI.BrandEnabledEvent, TResult>? brandEnabled = null,
            global::System.Func<global::ModerationAPI.CampaignClusterNewEvent, TResult>? campaignClusterNew = null,
            global::System.Func<global::ModerationAPI.CampaignClusterAllowedEvent, TResult>? campaignClusterAllowed = null,
            global::System.Func<global::ModerationAPI.CampaignClusterRejectedEvent, TResult>? campaignClusterRejected = null,
            global::System.Func<global::ModerationAPI.CampaignNewBrandNameEvent, TResult>? campaignNewBrandName = null,
            global::System.Func<global::ModerationAPI.CampaignNewWebsiteEvent, TResult>? campaignNewWebsite = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AuthorBlocked is { } __value0 && authorBlocked != null)
            {
                return authorBlocked(__value0);
            }
            else if (AuthorUnblocked is { } __value1 && authorUnblocked != null)
            {
                return authorUnblocked(__value1);
            }
            else if (AuthorSuspended is { } __value2 && authorSuspended != null)
            {
                return authorSuspended(__value2);
            }
            else if (AuthorUpdated is { } __value3 && authorUpdated != null)
            {
                return authorUpdated(__value3);
            }
            else if (AuthorTrustLevelChanged is { } __value4 && authorTrustLevelChanged != null)
            {
                return authorTrustLevelChanged(__value4);
            }
            else if (AuthorAction is { } __value5 && authorAction != null)
            {
                return authorAction(__value5);
            }
            else if (QueueItemNew is { } __value6 && queueItemNew != null)
            {
                return queueItemNew(__value6);
            }
            else if (ContentRejected is { } __value7 && contentRejected != null)
            {
                return contentRejected(__value7);
            }
            else if (ContentAllowed is { } __value8 && contentAllowed != null)
            {
                return contentAllowed(__value8);
            }
            else if (QueueItemResolved is { } __value9 && queueItemResolved != null)
            {
                return queueItemResolved(__value9);
            }
            else if (QueueItemAction is { } __value10 && queueItemAction != null)
            {
                return queueItemAction(__value10);
            }
            else if (QueueItemRejected is { } __value11 && queueItemRejected != null)
            {
                return queueItemRejected(__value11);
            }
            else if (QueueItemAllowed is { } __value12 && queueItemAllowed != null)
            {
                return queueItemAllowed(__value12);
            }
            else if (CampaignPaused is { } __value13 && campaignPaused != null)
            {
                return campaignPaused(__value13);
            }
            else if (CampaignResumed is { } __value14 && campaignResumed != null)
            {
                return campaignResumed(__value14);
            }
            else if (BrandBlocked is { } __value15 && brandBlocked != null)
            {
                return brandBlocked(__value15);
            }
            else if (BrandEnabled is { } __value16 && brandEnabled != null)
            {
                return brandEnabled(__value16);
            }
            else if (CampaignClusterNew is { } __value17 && campaignClusterNew != null)
            {
                return campaignClusterNew(__value17);
            }
            else if (CampaignClusterAllowed is { } __value18 && campaignClusterAllowed != null)
            {
                return campaignClusterAllowed(__value18);
            }
            else if (CampaignClusterRejected is { } __value19 && campaignClusterRejected != null)
            {
                return campaignClusterRejected(__value19);
            }
            else if (CampaignNewBrandName is { } __value20 && campaignNewBrandName != null)
            {
                return campaignNewBrandName(__value20);
            }
            else if (CampaignNewWebsite is { } __value21 && campaignNewWebsite != null)
            {
                return campaignNewWebsite(__value21);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::ModerationAPI.AuthorBlockedEvent>? authorBlocked = null,

            global::System.Action<global::ModerationAPI.AuthorUnblockedEvent>? authorUnblocked = null,

            global::System.Action<global::ModerationAPI.AuthorSuspendedEvent>? authorSuspended = null,

            global::System.Action<global::ModerationAPI.AuthorUpdatedEvent>? authorUpdated = null,

            global::System.Action<global::ModerationAPI.AuthorTrustLevelChangedEvent>? authorTrustLevelChanged = null,

            global::System.Action<global::ModerationAPI.AuthorActionEvent>? authorAction = null,

            global::System.Action<global::ModerationAPI.QueueItemNewEvent>? queueItemNew = null,

            global::System.Action<global::ModerationAPI.ContentRejectedEvent>? contentRejected = null,

            global::System.Action<global::ModerationAPI.ContentAllowedEvent>? contentAllowed = null,

            global::System.Action<global::ModerationAPI.QueueItemCompletedEvent>? queueItemResolved = null,

            global::System.Action<global::ModerationAPI.QueueItemActionEvent>? queueItemAction = null,

            global::System.Action<global::ModerationAPI.QueueItemRejectedEvent>? queueItemRejected = null,

            global::System.Action<global::ModerationAPI.QueueItemAllowedEvent>? queueItemAllowed = null,

            global::System.Action<global::ModerationAPI.CampaignPausedEvent>? campaignPaused = null,

            global::System.Action<global::ModerationAPI.CampaignResumedEvent>? campaignResumed = null,

            global::System.Action<global::ModerationAPI.BrandBlockedEvent>? brandBlocked = null,

            global::System.Action<global::ModerationAPI.BrandEnabledEvent>? brandEnabled = null,

            global::System.Action<global::ModerationAPI.CampaignClusterNewEvent>? campaignClusterNew = null,

            global::System.Action<global::ModerationAPI.CampaignClusterAllowedEvent>? campaignClusterAllowed = null,

            global::System.Action<global::ModerationAPI.CampaignClusterRejectedEvent>? campaignClusterRejected = null,

            global::System.Action<global::ModerationAPI.CampaignNewBrandNameEvent>? campaignNewBrandName = null,

            global::System.Action<global::ModerationAPI.CampaignNewWebsiteEvent>? campaignNewWebsite = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AuthorBlocked is { } __value0)
            {
                authorBlocked?.Invoke(__value0);
            }
            else if (AuthorUnblocked is { } __value1)
            {
                authorUnblocked?.Invoke(__value1);
            }
            else if (AuthorSuspended is { } __value2)
            {
                authorSuspended?.Invoke(__value2);
            }
            else if (AuthorUpdated is { } __value3)
            {
                authorUpdated?.Invoke(__value3);
            }
            else if (AuthorTrustLevelChanged is { } __value4)
            {
                authorTrustLevelChanged?.Invoke(__value4);
            }
            else if (AuthorAction is { } __value5)
            {
                authorAction?.Invoke(__value5);
            }
            else if (QueueItemNew is { } __value6)
            {
                queueItemNew?.Invoke(__value6);
            }
            else if (ContentRejected is { } __value7)
            {
                contentRejected?.Invoke(__value7);
            }
            else if (ContentAllowed is { } __value8)
            {
                contentAllowed?.Invoke(__value8);
            }
            else if (QueueItemResolved is { } __value9)
            {
                queueItemResolved?.Invoke(__value9);
            }
            else if (QueueItemAction is { } __value10)
            {
                queueItemAction?.Invoke(__value10);
            }
            else if (QueueItemRejected is { } __value11)
            {
                queueItemRejected?.Invoke(__value11);
            }
            else if (QueueItemAllowed is { } __value12)
            {
                queueItemAllowed?.Invoke(__value12);
            }
            else if (CampaignPaused is { } __value13)
            {
                campaignPaused?.Invoke(__value13);
            }
            else if (CampaignResumed is { } __value14)
            {
                campaignResumed?.Invoke(__value14);
            }
            else if (BrandBlocked is { } __value15)
            {
                brandBlocked?.Invoke(__value15);
            }
            else if (BrandEnabled is { } __value16)
            {
                brandEnabled?.Invoke(__value16);
            }
            else if (CampaignClusterNew is { } __value17)
            {
                campaignClusterNew?.Invoke(__value17);
            }
            else if (CampaignClusterAllowed is { } __value18)
            {
                campaignClusterAllowed?.Invoke(__value18);
            }
            else if (CampaignClusterRejected is { } __value19)
            {
                campaignClusterRejected?.Invoke(__value19);
            }
            else if (CampaignNewBrandName is { } __value20)
            {
                campaignNewBrandName?.Invoke(__value20);
            }
            else if (CampaignNewWebsite is { } __value21)
            {
                campaignNewWebsite?.Invoke(__value21);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::ModerationAPI.AuthorBlockedEvent>? authorBlocked = null,
            global::System.Action<global::ModerationAPI.AuthorUnblockedEvent>? authorUnblocked = null,
            global::System.Action<global::ModerationAPI.AuthorSuspendedEvent>? authorSuspended = null,
            global::System.Action<global::ModerationAPI.AuthorUpdatedEvent>? authorUpdated = null,
            global::System.Action<global::ModerationAPI.AuthorTrustLevelChangedEvent>? authorTrustLevelChanged = null,
            global::System.Action<global::ModerationAPI.AuthorActionEvent>? authorAction = null,
            global::System.Action<global::ModerationAPI.QueueItemNewEvent>? queueItemNew = null,
            global::System.Action<global::ModerationAPI.ContentRejectedEvent>? contentRejected = null,
            global::System.Action<global::ModerationAPI.ContentAllowedEvent>? contentAllowed = null,
            global::System.Action<global::ModerationAPI.QueueItemCompletedEvent>? queueItemResolved = null,
            global::System.Action<global::ModerationAPI.QueueItemActionEvent>? queueItemAction = null,
            global::System.Action<global::ModerationAPI.QueueItemRejectedEvent>? queueItemRejected = null,
            global::System.Action<global::ModerationAPI.QueueItemAllowedEvent>? queueItemAllowed = null,
            global::System.Action<global::ModerationAPI.CampaignPausedEvent>? campaignPaused = null,
            global::System.Action<global::ModerationAPI.CampaignResumedEvent>? campaignResumed = null,
            global::System.Action<global::ModerationAPI.BrandBlockedEvent>? brandBlocked = null,
            global::System.Action<global::ModerationAPI.BrandEnabledEvent>? brandEnabled = null,
            global::System.Action<global::ModerationAPI.CampaignClusterNewEvent>? campaignClusterNew = null,
            global::System.Action<global::ModerationAPI.CampaignClusterAllowedEvent>? campaignClusterAllowed = null,
            global::System.Action<global::ModerationAPI.CampaignClusterRejectedEvent>? campaignClusterRejected = null,
            global::System.Action<global::ModerationAPI.CampaignNewBrandNameEvent>? campaignNewBrandName = null,
            global::System.Action<global::ModerationAPI.CampaignNewWebsiteEvent>? campaignNewWebsite = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AuthorBlocked is { } __value0)
            {
                authorBlocked?.Invoke(__value0);
            }
            else if (AuthorUnblocked is { } __value1)
            {
                authorUnblocked?.Invoke(__value1);
            }
            else if (AuthorSuspended is { } __value2)
            {
                authorSuspended?.Invoke(__value2);
            }
            else if (AuthorUpdated is { } __value3)
            {
                authorUpdated?.Invoke(__value3);
            }
            else if (AuthorTrustLevelChanged is { } __value4)
            {
                authorTrustLevelChanged?.Invoke(__value4);
            }
            else if (AuthorAction is { } __value5)
            {
                authorAction?.Invoke(__value5);
            }
            else if (QueueItemNew is { } __value6)
            {
                queueItemNew?.Invoke(__value6);
            }
            else if (ContentRejected is { } __value7)
            {
                contentRejected?.Invoke(__value7);
            }
            else if (ContentAllowed is { } __value8)
            {
                contentAllowed?.Invoke(__value8);
            }
            else if (QueueItemResolved is { } __value9)
            {
                queueItemResolved?.Invoke(__value9);
            }
            else if (QueueItemAction is { } __value10)
            {
                queueItemAction?.Invoke(__value10);
            }
            else if (QueueItemRejected is { } __value11)
            {
                queueItemRejected?.Invoke(__value11);
            }
            else if (QueueItemAllowed is { } __value12)
            {
                queueItemAllowed?.Invoke(__value12);
            }
            else if (CampaignPaused is { } __value13)
            {
                campaignPaused?.Invoke(__value13);
            }
            else if (CampaignResumed is { } __value14)
            {
                campaignResumed?.Invoke(__value14);
            }
            else if (BrandBlocked is { } __value15)
            {
                brandBlocked?.Invoke(__value15);
            }
            else if (BrandEnabled is { } __value16)
            {
                brandEnabled?.Invoke(__value16);
            }
            else if (CampaignClusterNew is { } __value17)
            {
                campaignClusterNew?.Invoke(__value17);
            }
            else if (CampaignClusterAllowed is { } __value18)
            {
                campaignClusterAllowed?.Invoke(__value18);
            }
            else if (CampaignClusterRejected is { } __value19)
            {
                campaignClusterRejected?.Invoke(__value19);
            }
            else if (CampaignNewBrandName is { } __value20)
            {
                campaignNewBrandName?.Invoke(__value20);
            }
            else if (CampaignNewWebsite is { } __value21)
            {
                campaignNewWebsite?.Invoke(__value21);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                AuthorBlocked,
                typeof(global::ModerationAPI.AuthorBlockedEvent),
                AuthorUnblocked,
                typeof(global::ModerationAPI.AuthorUnblockedEvent),
                AuthorSuspended,
                typeof(global::ModerationAPI.AuthorSuspendedEvent),
                AuthorUpdated,
                typeof(global::ModerationAPI.AuthorUpdatedEvent),
                AuthorTrustLevelChanged,
                typeof(global::ModerationAPI.AuthorTrustLevelChangedEvent),
                AuthorAction,
                typeof(global::ModerationAPI.AuthorActionEvent),
                QueueItemNew,
                typeof(global::ModerationAPI.QueueItemNewEvent),
                ContentRejected,
                typeof(global::ModerationAPI.ContentRejectedEvent),
                ContentAllowed,
                typeof(global::ModerationAPI.ContentAllowedEvent),
                QueueItemResolved,
                typeof(global::ModerationAPI.QueueItemCompletedEvent),
                QueueItemAction,
                typeof(global::ModerationAPI.QueueItemActionEvent),
                QueueItemRejected,
                typeof(global::ModerationAPI.QueueItemRejectedEvent),
                QueueItemAllowed,
                typeof(global::ModerationAPI.QueueItemAllowedEvent),
                CampaignPaused,
                typeof(global::ModerationAPI.CampaignPausedEvent),
                CampaignResumed,
                typeof(global::ModerationAPI.CampaignResumedEvent),
                BrandBlocked,
                typeof(global::ModerationAPI.BrandBlockedEvent),
                BrandEnabled,
                typeof(global::ModerationAPI.BrandEnabledEvent),
                CampaignClusterNew,
                typeof(global::ModerationAPI.CampaignClusterNewEvent),
                CampaignClusterAllowed,
                typeof(global::ModerationAPI.CampaignClusterAllowedEvent),
                CampaignClusterRejected,
                typeof(global::ModerationAPI.CampaignClusterRejectedEvent),
                CampaignNewBrandName,
                typeof(global::ModerationAPI.CampaignNewBrandNameEvent),
                CampaignNewWebsite,
                typeof(global::ModerationAPI.CampaignNewWebsiteEvent),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(WebhookEvent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.AuthorBlockedEvent?>.Default.Equals(AuthorBlocked, other.AuthorBlocked) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.AuthorUnblockedEvent?>.Default.Equals(AuthorUnblocked, other.AuthorUnblocked) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.AuthorSuspendedEvent?>.Default.Equals(AuthorSuspended, other.AuthorSuspended) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.AuthorUpdatedEvent?>.Default.Equals(AuthorUpdated, other.AuthorUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.AuthorTrustLevelChangedEvent?>.Default.Equals(AuthorTrustLevelChanged, other.AuthorTrustLevelChanged) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.AuthorActionEvent?>.Default.Equals(AuthorAction, other.AuthorAction) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.QueueItemNewEvent?>.Default.Equals(QueueItemNew, other.QueueItemNew) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.ContentRejectedEvent?>.Default.Equals(ContentRejected, other.ContentRejected) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.ContentAllowedEvent?>.Default.Equals(ContentAllowed, other.ContentAllowed) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.QueueItemCompletedEvent?>.Default.Equals(QueueItemResolved, other.QueueItemResolved) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.QueueItemActionEvent?>.Default.Equals(QueueItemAction, other.QueueItemAction) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.QueueItemRejectedEvent?>.Default.Equals(QueueItemRejected, other.QueueItemRejected) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.QueueItemAllowedEvent?>.Default.Equals(QueueItemAllowed, other.QueueItemAllowed) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.CampaignPausedEvent?>.Default.Equals(CampaignPaused, other.CampaignPaused) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.CampaignResumedEvent?>.Default.Equals(CampaignResumed, other.CampaignResumed) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.BrandBlockedEvent?>.Default.Equals(BrandBlocked, other.BrandBlocked) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.BrandEnabledEvent?>.Default.Equals(BrandEnabled, other.BrandEnabled) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.CampaignClusterNewEvent?>.Default.Equals(CampaignClusterNew, other.CampaignClusterNew) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.CampaignClusterAllowedEvent?>.Default.Equals(CampaignClusterAllowed, other.CampaignClusterAllowed) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.CampaignClusterRejectedEvent?>.Default.Equals(CampaignClusterRejected, other.CampaignClusterRejected) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.CampaignNewBrandNameEvent?>.Default.Equals(CampaignNewBrandName, other.CampaignNewBrandName) &&
                global::System.Collections.Generic.EqualityComparer<global::ModerationAPI.CampaignNewWebsiteEvent?>.Default.Equals(CampaignNewWebsite, other.CampaignNewWebsite)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(WebhookEvent obj1, WebhookEvent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<WebhookEvent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(WebhookEvent obj1, WebhookEvent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is WebhookEvent o && Equals(o);
        }
    }
}

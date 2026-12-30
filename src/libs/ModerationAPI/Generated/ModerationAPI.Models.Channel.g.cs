
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class Channel
    {
        /// <summary>
        /// The ID of the channel.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The ID of the project the channel is in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProjectId { get; set; }

        /// <summary>
        /// The key you pass as `channel` when you moderate content. Unique in the project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// The channel's name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The channel's description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Whether requests that name no channel use this one. Each project has one default channel.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isDefault")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsDefault { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contentType")]
        public global::ModerationAPI.ChannelContentType? ContentType { get; set; }

        /// <summary>
        /// `ACTIVE` flags content. `DRY_RUN` evaluates content without flagging it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("flaggingMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.ChannelFlaggingModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.ChannelFlaggingMode FlaggingMode { get; set; }

        /// <summary>
        /// Whether earlier messages in the conversation are read when moderating a message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contextEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ContextEnabled { get; set; }

        /// <summary>
        /// Whether images are moderated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enableImageModeration")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EnableImageModeration { get; set; }

        /// <summary>
        /// Whether videos are moderated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enableVideoModeration")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EnableVideoModeration { get; set; }

        /// <summary>
        /// Whether audio is moderated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enableAudioModeration")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EnableAudioModeration { get; set; }

        /// <summary>
        /// Whether real-time voice streams are moderated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enableVoiceModeration")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EnableVoiceModeration { get; set; }

        /// <summary>
        /// Whether audio and video transcripts are returned in responses.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("includeTranscriptInResponse")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IncludeTranscriptInResponse { get; set; }

        /// <summary>
        /// Trade-off between transcription speed and accuracy.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcriptionQuality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.ChannelTranscriptionQualityJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.ChannelTranscriptionQuality TranscriptionQuality { get; set; }

        /// <summary>
        /// Whether look-alike Unicode characters are normalized before moderation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unicodeSpoofDetectionEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool UnicodeSpoofDetectionEnabled { get; set; }

        /// <summary>
        /// Least seconds between the extra frames captured inside a long video scene.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frameCaptureInterval")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double FrameCaptureInterval { get; set; }

        /// <summary>
        /// The most frames moderated per video. Each scene gets a frame first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxFramesPerVideo")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxFramesPerVideo { get; set; }

        /// <summary>
        /// Has no effect. Frames are always picked by scene, across the whole video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spreadFrames")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool SpreadFrames { get; set; }

        /// <summary>
        /// `FIRST_MATCH`: the first matching rule, by priority, decides the action. `MOST_RESTRICTIVE`: every matching rule counts, and the strictest action wins.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ruleEvaluationMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.ChannelRuleEvaluationModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.ChannelRuleEvaluationMode RuleEvaluationMode { get; set; }

        /// <summary>
        /// The action when no rule matches.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ruleDefaultAction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.ChannelRuleDefaultActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.ChannelRuleDefaultAction RuleDefaultAction { get; set; }

        /// <summary>
        /// Whether the severity score decides the action after the custom rules: reject at `severityThresholdBlock`, review at `severityThresholdReview`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("severityTriageEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool SeverityTriageEnabled { get; set; }

        /// <summary>
        /// The severity score (0 to 100) at which content goes to review.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("severityThresholdReview")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SeverityThresholdReview { get; set; }

        /// <summary>
        /// The severity score (0 to 100) at which content is rejected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("severityThresholdBlock")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SeverityThresholdBlock { get; set; }

        /// <summary>
        /// Whether the project's casebook (past moderator decisions on similar content) decides the action on this channel. Needs a plan with the casebook.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("casebookRuleEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CasebookRuleEnabled { get; set; }

        /// <summary>
        /// Where the casebook rule runs: the number of custom rules that run before it. Null runs it after all custom rules, just before severity triage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("casebookRulePosition")]
        public int? CasebookRulePosition { get; set; }

        /// <summary>
        /// When the channel was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// When the channel was last changed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Channel" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the channel.
        /// </param>
        /// <param name="projectId">
        /// The ID of the project the channel is in.
        /// </param>
        /// <param name="key">
        /// The key you pass as `channel` when you moderate content. Unique in the project.
        /// </param>
        /// <param name="name">
        /// The channel's name.
        /// </param>
        /// <param name="isDefault">
        /// Whether requests that name no channel use this one. Each project has one default channel.
        /// </param>
        /// <param name="flaggingMode">
        /// `ACTIVE` flags content. `DRY_RUN` evaluates content without flagging it.
        /// </param>
        /// <param name="contextEnabled">
        /// Whether earlier messages in the conversation are read when moderating a message.
        /// </param>
        /// <param name="enableImageModeration">
        /// Whether images are moderated.
        /// </param>
        /// <param name="enableVideoModeration">
        /// Whether videos are moderated.
        /// </param>
        /// <param name="enableAudioModeration">
        /// Whether audio is moderated.
        /// </param>
        /// <param name="enableVoiceModeration">
        /// Whether real-time voice streams are moderated.
        /// </param>
        /// <param name="includeTranscriptInResponse">
        /// Whether audio and video transcripts are returned in responses.
        /// </param>
        /// <param name="transcriptionQuality">
        /// Trade-off between transcription speed and accuracy.
        /// </param>
        /// <param name="unicodeSpoofDetectionEnabled">
        /// Whether look-alike Unicode characters are normalized before moderation.
        /// </param>
        /// <param name="frameCaptureInterval">
        /// Least seconds between the extra frames captured inside a long video scene.
        /// </param>
        /// <param name="maxFramesPerVideo">
        /// The most frames moderated per video. Each scene gets a frame first.
        /// </param>
        /// <param name="spreadFrames">
        /// Has no effect. Frames are always picked by scene, across the whole video.
        /// </param>
        /// <param name="ruleEvaluationMode">
        /// `FIRST_MATCH`: the first matching rule, by priority, decides the action. `MOST_RESTRICTIVE`: every matching rule counts, and the strictest action wins.
        /// </param>
        /// <param name="ruleDefaultAction">
        /// The action when no rule matches.
        /// </param>
        /// <param name="severityTriageEnabled">
        /// Whether the severity score decides the action after the custom rules: reject at `severityThresholdBlock`, review at `severityThresholdReview`.
        /// </param>
        /// <param name="severityThresholdReview">
        /// The severity score (0 to 100) at which content goes to review.
        /// </param>
        /// <param name="severityThresholdBlock">
        /// The severity score (0 to 100) at which content is rejected.
        /// </param>
        /// <param name="casebookRuleEnabled">
        /// Whether the project's casebook (past moderator decisions on similar content) decides the action on this channel. Needs a plan with the casebook.
        /// </param>
        /// <param name="createdAt">
        /// When the channel was created.
        /// </param>
        /// <param name="updatedAt">
        /// When the channel was last changed.
        /// </param>
        /// <param name="description">
        /// The channel's description.
        /// </param>
        /// <param name="contentType"></param>
        /// <param name="casebookRulePosition">
        /// Where the casebook rule runs: the number of custom rules that run before it. Null runs it after all custom rules, just before severity triage.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Channel(
            string id,
            string projectId,
            string key,
            string name,
            bool isDefault,
            global::ModerationAPI.ChannelFlaggingMode flaggingMode,
            bool contextEnabled,
            bool enableImageModeration,
            bool enableVideoModeration,
            bool enableAudioModeration,
            bool enableVoiceModeration,
            bool includeTranscriptInResponse,
            global::ModerationAPI.ChannelTranscriptionQuality transcriptionQuality,
            bool unicodeSpoofDetectionEnabled,
            double frameCaptureInterval,
            int maxFramesPerVideo,
            bool spreadFrames,
            global::ModerationAPI.ChannelRuleEvaluationMode ruleEvaluationMode,
            global::ModerationAPI.ChannelRuleDefaultAction ruleDefaultAction,
            bool severityTriageEnabled,
            int severityThresholdReview,
            int severityThresholdBlock,
            bool casebookRuleEnabled,
            string createdAt,
            string updatedAt,
            string? description,
            global::ModerationAPI.ChannelContentType? contentType,
            int? casebookRulePosition)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ProjectId = projectId ?? throw new global::System.ArgumentNullException(nameof(projectId));
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.IsDefault = isDefault;
            this.ContentType = contentType;
            this.FlaggingMode = flaggingMode;
            this.ContextEnabled = contextEnabled;
            this.EnableImageModeration = enableImageModeration;
            this.EnableVideoModeration = enableVideoModeration;
            this.EnableAudioModeration = enableAudioModeration;
            this.EnableVoiceModeration = enableVoiceModeration;
            this.IncludeTranscriptInResponse = includeTranscriptInResponse;
            this.TranscriptionQuality = transcriptionQuality;
            this.UnicodeSpoofDetectionEnabled = unicodeSpoofDetectionEnabled;
            this.FrameCaptureInterval = frameCaptureInterval;
            this.MaxFramesPerVideo = maxFramesPerVideo;
            this.SpreadFrames = spreadFrames;
            this.RuleEvaluationMode = ruleEvaluationMode;
            this.RuleDefaultAction = ruleDefaultAction;
            this.SeverityTriageEnabled = severityTriageEnabled;
            this.SeverityThresholdReview = severityThresholdReview;
            this.SeverityThresholdBlock = severityThresholdBlock;
            this.CasebookRuleEnabled = casebookRuleEnabled;
            this.CasebookRulePosition = casebookRulePosition;
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.UpdatedAt = updatedAt ?? throw new global::System.ArgumentNullException(nameof(updatedAt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Channel" /> class.
        /// </summary>
        public Channel()
        {
        }

    }
}
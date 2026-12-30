
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ManagementChannelsUpdateRequest
    {
        /// <summary>
        /// The channel's name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The key you pass as `channel` when you moderate content. Changing it breaks integrations that send the old key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// The channel's description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The kind of content the channel moderates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contentType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.ManagementChannelsUpdateRequestContentTypeJsonConverter))]
        public global::ModerationAPI.ManagementChannelsUpdateRequestContentType? ContentType { get; set; }

        /// <summary>
        /// `ACTIVE` flags content. `DRY_RUN` evaluates content without flagging it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("flaggingMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.ManagementChannelsUpdateRequestFlaggingModeJsonConverter))]
        public global::ModerationAPI.ManagementChannelsUpdateRequestFlaggingMode? FlaggingMode { get; set; }

        /// <summary>
        /// Whether earlier messages in the conversation are read when moderating a message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contextEnabled")]
        public bool? ContextEnabled { get; set; }

        /// <summary>
        /// Whether images are moderated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enableImageModeration")]
        public bool? EnableImageModeration { get; set; }

        /// <summary>
        /// Whether videos are moderated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enableVideoModeration")]
        public bool? EnableVideoModeration { get; set; }

        /// <summary>
        /// Whether audio is moderated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enableAudioModeration")]
        public bool? EnableAudioModeration { get; set; }

        /// <summary>
        /// Whether real-time voice streams are moderated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enableVoiceModeration")]
        public bool? EnableVoiceModeration { get; set; }

        /// <summary>
        /// Whether audio and video transcripts are returned in responses.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("includeTranscriptInResponse")]
        public bool? IncludeTranscriptInResponse { get; set; }

        /// <summary>
        /// Trade-off between transcription speed and accuracy.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcriptionQuality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.ManagementChannelsUpdateRequestTranscriptionQualityJsonConverter))]
        public global::ModerationAPI.ManagementChannelsUpdateRequestTranscriptionQuality? TranscriptionQuality { get; set; }

        /// <summary>
        /// Whether look-alike Unicode characters are normalized before moderation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unicodeSpoofDetectionEnabled")]
        public bool? UnicodeSpoofDetectionEnabled { get; set; }

        /// <summary>
        /// Least seconds between the extra frames captured inside a long video scene.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frameCaptureInterval")]
        public double? FrameCaptureInterval { get; set; }

        /// <summary>
        /// The most frames moderated per video. Each scene gets a frame first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxFramesPerVideo")]
        public int? MaxFramesPerVideo { get; set; }

        /// <summary>
        /// Has no effect. Frames are always picked by scene, across the whole video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spreadFrames")]
        public bool? SpreadFrames { get; set; }

        /// <summary>
        /// `FIRST_MATCH`: the first matching rule, by priority, decides the action. `MOST_RESTRICTIVE`: every matching rule counts, and the strictest action wins.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ruleEvaluationMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.ManagementChannelsUpdateRequestRuleEvaluationModeJsonConverter))]
        public global::ModerationAPI.ManagementChannelsUpdateRequestRuleEvaluationMode? RuleEvaluationMode { get; set; }

        /// <summary>
        /// The action when no rule matches.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ruleDefaultAction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.ManagementChannelsUpdateRequestRuleDefaultActionJsonConverter))]
        public global::ModerationAPI.ManagementChannelsUpdateRequestRuleDefaultAction? RuleDefaultAction { get; set; }

        /// <summary>
        /// Whether the severity score decides the action after the custom rules: reject at `severityThresholdBlock`, review at `severityThresholdReview`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("severityTriageEnabled")]
        public bool? SeverityTriageEnabled { get; set; }

        /// <summary>
        /// The severity score (0 to 100) at which content goes to review.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("severityThresholdReview")]
        public int? SeverityThresholdReview { get; set; }

        /// <summary>
        /// The severity score (0 to 100) at which content is rejected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("severityThresholdBlock")]
        public int? SeverityThresholdBlock { get; set; }

        /// <summary>
        /// Whether the project's casebook (past moderator decisions on similar content) decides the action on this channel. Needs a plan with the casebook.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("casebookRuleEnabled")]
        public bool? CasebookRuleEnabled { get; set; }

        /// <summary>
        /// Where the casebook rule runs: the number of custom rules that run before it. Null runs it after all custom rules, just before severity triage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("casebookRulePosition")]
        public int? CasebookRulePosition { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagementChannelsUpdateRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// The channel's name.
        /// </param>
        /// <param name="key">
        /// The key you pass as `channel` when you moderate content. Changing it breaks integrations that send the old key.
        /// </param>
        /// <param name="description">
        /// The channel's description.
        /// </param>
        /// <param name="contentType">
        /// The kind of content the channel moderates.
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
        /// <param name="casebookRulePosition">
        /// Where the casebook rule runs: the number of custom rules that run before it. Null runs it after all custom rules, just before severity triage.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ManagementChannelsUpdateRequest(
            string? name,
            string? key,
            string? description,
            global::ModerationAPI.ManagementChannelsUpdateRequestContentType? contentType,
            global::ModerationAPI.ManagementChannelsUpdateRequestFlaggingMode? flaggingMode,
            bool? contextEnabled,
            bool? enableImageModeration,
            bool? enableVideoModeration,
            bool? enableAudioModeration,
            bool? enableVoiceModeration,
            bool? includeTranscriptInResponse,
            global::ModerationAPI.ManagementChannelsUpdateRequestTranscriptionQuality? transcriptionQuality,
            bool? unicodeSpoofDetectionEnabled,
            double? frameCaptureInterval,
            int? maxFramesPerVideo,
            bool? spreadFrames,
            global::ModerationAPI.ManagementChannelsUpdateRequestRuleEvaluationMode? ruleEvaluationMode,
            global::ModerationAPI.ManagementChannelsUpdateRequestRuleDefaultAction? ruleDefaultAction,
            bool? severityTriageEnabled,
            int? severityThresholdReview,
            int? severityThresholdBlock,
            bool? casebookRuleEnabled,
            int? casebookRulePosition)
        {
            this.Name = name;
            this.Key = key;
            this.Description = description;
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
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagementChannelsUpdateRequest" /> class.
        /// </summary>
        public ManagementChannelsUpdateRequest()
        {
        }

    }
}
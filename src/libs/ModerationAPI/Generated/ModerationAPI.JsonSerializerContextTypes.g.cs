
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RuleCondition? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RuleConditionOperator? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AnyOf<string, double?, bool?, global::System.Collections.Generic.IList<string>>? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicAuthor? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicAuthorStatus? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicAuthorTrustLevel? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicAuthorBlock? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicAuthorRiskEvaluation? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicAuthorMetrics? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicAuthorMetadata? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.Queue? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueWithCounts? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItem? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.OneOf<global::ModerationAPI.QueueItemContentText, global::ModerationAPI.QueueItemContentImage, global::ModerationAPI.QueueItemContentVideo, global::ModerationAPI.QueueItemContentAudio, global::ModerationAPI.QueueItemContentObject>? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemContentText? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemContentImage? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemContentVideo? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemContentAudio? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemContentObject? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemContentObjectDataText? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemContentObjectDataImage? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemContentObjectDataVideo? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemContentObjectDataAudio? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.QueueItemLabel>? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemLabel? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.QueueItemLabelMatche>? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemLabelMatche? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemLabelMatcheSignals? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemLabelMatcheSignalsBrandImpersonation? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemStatus? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.Project? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ProjectGlobalFlaggingMode? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ProjectWithKey? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ProjectWithKeyGlobalFlaggingMode? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ProjectApiKey? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.Channel? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ChannelContentType? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ChannelFlaggingMode? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ChannelTranscriptionQuality? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ChannelRuleEvaluationMode? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ChannelRuleDefaultAction? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ChannelPolicy? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ChannelPolicyType? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ChannelGuideline? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ChannelWordlist? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ChannelWordlistType? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.Rule? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ModerationAPI.RuleConditionItem>>? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.RuleConditionItem>? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RuleConditionItem? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RuleConditionItemOperator? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RuleAction? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RuleField? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RuleFieldType? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RuleFieldFormat? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.RuleFieldOperator>? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RuleFieldOperator? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorBlockedEvent? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorBlockedEventData? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicActionPerformedAuthor? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicActionPerformedAuthorQueue? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicModerator? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorUnblockedEvent? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorUnblockedEventData? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorSuspendedEvent? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorSuspendedEventData? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorUpdatedEvent? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorUpdatedEventData? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorTrustLevelChangedEvent? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorTrustLevelChangedEventData? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorActionEvent? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorActionEventData? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemNewEvent? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemNewEventData? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemEvent? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItem? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemEventQueue? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.PublicQueueItemLabelsVariant1Item>? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemLabelsVariant1Item? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.PublicQueueItemLabelsVariant1ItemMatche>? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemLabelsVariant1ItemMatche? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemLabelsVariant1ItemMatcheSignals? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemLabelsVariant1ItemMatcheSignalsBrandImpersonation? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemContentText? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemContentImage? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemContentVideo? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemContentAudio? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemContentObject? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemContentObjectDataText? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemContentObjectDataImage? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemContentObjectDataVideo? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemContentObjectDataAudio? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemClientAction? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemClientActionAction? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemClientActionBehavior? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicQueueItemMetaType? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemCompletedEvent? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemCompletedEventData? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemActionEvent? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemActionEventData? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicActionPerformed? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicActionPerformedQueue? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemRejectedEvent? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemRejectedEventData? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemAllowedEvent? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemAllowedEventData? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignPausedEvent? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignPausedEventData? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaign? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaignDeclared? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaignStatus? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignResumedEvent? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignResumedEventData? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BrandBlockedEvent? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BrandBlockedEventData? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicBrand? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicBrandStatus? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BrandEnabledEvent? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BrandEnabledEventData? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterNewEvent? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterNewEventData? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaignClusterEvent? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaignClusterEventCluster? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaignClusterEventClusterStatus? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaignClusterEventClusterPurpose? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaignClusterEventClusterPurposeVerdict? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterAllowedEvent? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterAllowedEventData? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterRejectedEvent? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterRejectedEventData? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignNewBrandNameEvent? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignNewBrandNameEventData? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaignBrandNameEvent? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaignBrandNameEventMatch? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignNewWebsiteEvent? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignNewWebsiteEventData? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PublicCampaignWebsiteEvent? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhookEvent? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhookEventDiscriminator? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhookEventDiscriminatorType? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceStartFrame? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceStartFrameEvent? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceStartFrameMediaFormat? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.VoiceStartFrameTrack>? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceStartFrameTrack? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceStartFrameTrackName? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceMediaFrame? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceMediaFrameEvent? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceMediaFrameMedia? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceMediaFrameMediaTrack? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceStopFrame? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceStopFrameEvent? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceSessionStarted? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceSessionStartedEvent? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceUtteranceFinal? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceUtteranceFinalEvent? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceUtteranceFinalTrack? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceUtteranceFinalRecommendation? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceUtteranceFinalRecommendationAction? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceSessionEnded? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceSessionEndedEvent? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceSessionEndedStats? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.VoiceSessionEndedStatsActions? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.Pagination? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ErrorIssue? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.AnyOf<string, double?>>? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AnyOf<string, double?>? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BadRequestError? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BadRequestErrorCode? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ErrorIssue>? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthenticationError? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthenticationErrorCode? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PermissionDeniedError? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.PermissionDeniedErrorCode? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NotFoundError? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NotFoundErrorCode? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ConflictError? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ConflictErrorCode? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UnprocessableEntityError? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UnprocessableEntityErrorCode? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RateLimitError? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RateLimitErrorCode? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.InternalServerError? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.InternalServerErrorCode? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorOpenCreateRequest? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorOpenCreateRequestMetadata? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorOpenUpdateRequest? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorOpenUpdateRequestMetadata? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateFeedbackRequest? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateFeedbackRequestType? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateFeedbackRequestSource? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ResolveQueueItemsRequest? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsCreateRequest? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsCreateRequestType? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsCreateRequestQueueBehaviour? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsCreateRequestPosition? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ActionsCreateRequestPossibleValue>? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsCreateRequestPossibleValue? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsUpdateRequest? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsUpdateRequestType? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsUpdateRequestQueueBehaviour? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsUpdateRequestPosition? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ActionsUpdateRequestPossibleValue>? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsUpdateRequestPossibleValue? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsExecuteRequest? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RejectContentRequest? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AllowContentRequest? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BlockAuthorRequest? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.SuspendAuthorRequest? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UnblockAuthorRequest? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicCreateRequest? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.WebhooksPublicCreateRequestEventType>? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicCreateRequestEventType? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicUpdateRequest? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.WebhooksPublicUpdateRequestEventType>? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicUpdateRequestEventType? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateWordlistRequest? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WordlistUpdateRequest? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WordlistAddWordsRequest? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequest? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestContentText? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestContentImage? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestContentVideo? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestContentAudio? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestContentObject? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestContentObjectDataText? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestContentObjectDataImage? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestContentObjectDataVideo? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestContentObjectDataAudio? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestMetaType? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestCampaign? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestClientAction? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestClientActionAction? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestClientActionBehavior? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieToxicity? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPoliciePersonalInformation? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieHate? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieIllicit? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieIllicitDrugs? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieIllicitAlcohol? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieIllicitFirearms? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieIllicitTobacco? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieIllicitGambling? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieCannabis? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieAdult? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieCrypto? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieSexual? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieSexualMinors? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieProfanity? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieViolence? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieSelfHarm? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieSpam? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieLowQualityContent? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieFaceDetection? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieFaceDetectionComparator? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieSelfPromotion? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPoliciePolitical? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieReligion? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieThreat? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieSexualSolicitation? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieChannelCircumvention? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieIllegalTrade? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieAlcohol? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieDrugs? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieGambling? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieTobacco? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieWeapons? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPoliciePromotion? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieExtremism? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieCodeAbuse? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieUnicodeSpoofing? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::ModerationAPI.NewModerateModerateRequestPolicieUnicodeSpoofingSignals2>? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieUnicodeSpoofingSignals2? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPoliciePiiMasking? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::ModerationAPI.NewModerateModerateRequestPoliciePiiMaskingEntities2>? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPoliciePiiMaskingEntities2? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieUrlMasking? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::ModerationAPI.NewModerateModerateRequestPolicieUrlMaskingEntities2>? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieUrlMaskingEntities2? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieUrlRisk? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateRequestPolicieGuideline? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementProjectsCreateRequest? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementProjectsUpdateRequest? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementProjectsUpdateRequestGlobalFlaggingMode? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementProjectsDuplicateRequest? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateProjectApiKeyRequest? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsCreateRequest? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsCreateRequestContentType? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsUpdateRequest? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsUpdateRequestContentType? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsUpdateRequestFlaggingMode? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsUpdateRequestTranscriptionQuality? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsUpdateRequestRuleEvaluationMode? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsUpdateRequestRuleDefaultAction? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsDuplicateRequest? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateChannelPoliciesRequest? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.UpdateChannelPoliciesRequestPolicie>? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateChannelPoliciesRequestPolicie? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateChannelGuidelinesRequest? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.UpdateChannelGuidelinesRequestGuideline>? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateChannelGuidelinesRequestGuideline? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateChannelWordlistsRequest? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.UpdateChannelWordlistsRequestWordlist>? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateChannelWordlistsRequestWordlist? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateChannelWordlistsRequestWordlistType? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateRuleRequest? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ModerationAPI.RuleCondition>>? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.RuleCondition>? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateRuleRequestAction? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateRuleRequest? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateRuleRequestAction? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.SimulateRulesRequest? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.SimulateRulesRequestRule>? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.SimulateRulesRequestRule? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.SimulateRulesRequestRuleAction? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.SimulateRulesRequestEvaluationMode? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateCampaignRequest? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateCampaignRequestDeclared? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateCampaignRequest? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateCampaignRequestDeclared? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateBrandRequest? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateBrandRequest? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsSummaryRange? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsPoliciesRange? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsAuthorsRange? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsChannelsRange? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsVolumesRange? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsAutomationRange? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorOpenListAuthorsSortBy? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorOpenListAuthorsSortDirection? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenGetItemsSort? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpgradeChannelPolicyPolicyId? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsSummaryResponse? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsSummaryResponseRange? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsSummaryResponseTotals? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsSummaryResponsePreviousPeriod? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsSummaryResponseFlagRateSpike? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsPoliciesResponse? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsPoliciesResponseRange? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.GetAnalyticsPoliciesResponsePolicie>? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsPoliciesResponsePolicie? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsAuthorsResponse? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsAuthorsResponseRange? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.GetAnalyticsAuthorsResponseAuthor>? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsAuthorsResponseAuthor? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsChannelsResponse? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsChannelsResponseRange? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.GetAnalyticsChannelsResponseChannel>? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsChannelsResponseChannel? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsVolumesResponse? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsVolumesResponseRange? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsVolumesResponseBucket? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.GetAnalyticsVolumesResponseVolume>? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsVolumesResponseVolume? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsAutomationResponse? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsAutomationResponseRange? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.GetAnalyticsAutomationResponseRule>? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetAnalyticsAutomationResponseRule? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorOpenListAuthorsResponse? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.PublicAuthor>? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorDeleteResponse? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateFeedbackResponse? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ListQueuesResponse? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.Queue>? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenGetQueueResponse? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenGetStatsResponse? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenGetStatsResponseReviewStats? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.QueueViewOpenGetStatsResponseTopReviewer>? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenGetStatsResponseTopReviewer? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenGetStatsResponseTrends? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.QueueViewOpenGetStatsResponseTrendsDailyReviewCount>? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenGetStatsResponseTrendsDailyReviewCount? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenGetItemsResponse? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.QueueItem>? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenResolveItemResponse? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ResolveQueueItemsResponse? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenUnresolveItemResponse? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueViewOpenUnresolveItemResponseStatus? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsListResponse? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ActionsListResponseDataItem>? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsListResponseDataItem? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsListResponseDataItemType? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsListResponseDataItemQueueBehaviour? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsListResponseDataItemPosition? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ActionsListResponseDataItemPossibleValue>? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsListResponseDataItemPossibleValue? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsCreateResponse? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsCreateResponseType? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsCreateResponseQueueBehaviour? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsCreateResponsePosition? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ActionsCreateResponsePossibleValue>? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsCreateResponsePossibleValue? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsGetResponse? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsGetResponseType? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsGetResponseQueueBehaviour? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsGetResponsePosition? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ActionsGetResponsePossibleValue>? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsGetResponsePossibleValue? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsUpdateResponse? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsUpdateResponseType? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsUpdateResponseQueueBehaviour? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsUpdateResponsePosition? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ActionsUpdateResponsePossibleValue>? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsUpdateResponsePossibleValue? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsDeleteResponse? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ActionsExecuteResponse? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.RejectContentResponse? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AllowContentResponse? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BlockAuthorResponse? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.SuspendAuthorResponse? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UnblockAuthorResponse? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicListResponse? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.WebhooksPublicListResponseDataItem>? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicListResponseDataItem? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.WebhooksPublicListResponseDataItemEventType>? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicListResponseDataItemEventType? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicListResponseDataItemPayloadVersion? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicCreateResponse? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.WebhooksPublicCreateResponseEventType>? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicCreateResponseEventType? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicCreateResponsePayloadVersion? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicGetResponse? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.WebhooksPublicGetResponseEventType>? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicGetResponseEventType? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicGetResponsePayloadVersion? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicUpdateResponse? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.WebhooksPublicUpdateResponseEventType>? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicUpdateResponseEventType? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicUpdateResponsePayloadVersion? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicDeleteResponse? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WebhooksPublicGetSecretResponse? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AccountGetResponse? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AccountGetResponseCurrentProject? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WordlistListResponse? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.WordlistListResponseDataItem>? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WordlistListResponseDataItem? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateWordlistResponse? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WordlistGetWordlistPublicResponse? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WordlistUpdateResponse? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.DeleteWordlistResponse? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WordlistWordlistEmbeddingStatusResponse? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WordlistAddWordsResponse? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.WordlistRemoveWordsResponse? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponse? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseContent? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseContentModifiedVariant1ModifiedNestedObjectContentText? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseContentModifiedVariant1ModifiedNestedObjectContentImage? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseContentModifiedVariant1ModifiedNestedObjectContentVideo? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseContentModifiedVariant1ModifiedNestedObjectContentAudio? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseAuthor? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseAuthorBlock? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseAuthorStatus? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseAuthorTrustLevel? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseEvaluation? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseRecommendation? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseRecommendationAction? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.AnyOf<global::ModerationAPI.NewModerateModerateResponseRecommendationReasonCode?, string>>? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AnyOf<global::ModerationAPI.NewModerateModerateResponseRecommendationReasonCode?, string>? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseRecommendationReasonCode? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.NewModerateModerateResponseRecommendationMatchedRule>? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseRecommendationMatchedRule? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseCasebook? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseCasebookVerdict? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseCasebookTopic? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseCampaign? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseCampaignStatus? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseCampaignBrandStatus? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.NewModerateModerateResponseCampaignSignal>? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseCampaignSignal? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseCampaignCluster? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseCampaignClusterStatus? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.OneOf<global::ModerationAPI.NewModerateModerateResponsePolicieClassifierOutput, global::ModerationAPI.NewModerateModerateResponsePolicieEntityMatcherOutput>? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponsePolicieClassifierOutput? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.NewModerateModerateResponsePolicieClassifierOutputLabel>? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponsePolicieClassifierOutputLabel? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponsePolicieEntityMatcherOutput? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.NewModerateModerateResponsePolicieEntityMatcherOutputMatche>? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponsePolicieEntityMatcherOutputMatche? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponsePolicieEntityMatcherOutputMatcheSignals? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponsePolicieEntityMatcherOutputMatcheSignalsBrandImpersonation? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponsePolicieEntityMatcherOutputMatcheSignalsBrandImpersonationMethod? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseInsightSentimentInsight? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseInsightSentimentInsightValue? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseInsightSentimentInsightScores? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseInsightLanguageInsight? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseInsightCuriosityInsight? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseInsightRespectInsight? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseInsightPersonalStoryInsight? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseInsightCompassionInsight? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseMeta? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseMetaStatus? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.NewModerateModerateResponseError>? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.NewModerateModerateResponseError? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementProjectsListResponse? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.Project>? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementProjectsDeleteResponse? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsListResponse? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.Channel>? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ManagementChannelsDeleteResponse? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetChannelPoliciesResponse? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ChannelPolicy>? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateChannelPoliciesResponse? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpgradeChannelPolicyResponse? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetChannelGuidelinesResponse? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ChannelGuideline>? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateChannelGuidelinesResponse? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetChannelWordlistsResponse? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ChannelWordlist>? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateChannelWordlistsResponse? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ListRulesResponse? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.Rule>? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.DeleteRuleResponse? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetRuleFieldsResponse? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.RuleField>? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.SimulateRulesResponse? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.SimulateRulesResponseActual? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.SimulateRulesResponseSimulated? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.SimulateRulesResponseTimeRange? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ListCampaignsResponse? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ListCampaignsResponseDataItem>? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ListCampaignsResponseDataItem? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ListCampaignsResponseDataItemDeclared? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ListCampaignsResponseDataItemStatus? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateCampaignResponse? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateCampaignResponseDeclared? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateCampaignResponseStatus? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetCampaignResponse? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetCampaignResponseDeclared? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetCampaignResponseStatus? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateCampaignResponse? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateCampaignResponseDeclared? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateCampaignResponseStatus? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.DeleteCampaignResponse? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ListBrandsResponse? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::ModerationAPI.ListBrandsResponseDataItem>? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ListBrandsResponseDataItem? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.ListBrandsResponseDataItemStatus? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateBrandResponse? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CreateBrandResponseStatus? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetBrandResponse? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.GetBrandResponseStatus? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateBrandResponse? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.UpdateBrandResponseStatus? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.DeleteBrandResponse? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorBlockedWebhookVersion? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorUnblockedWebhookVersion? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorSuspendedWebhookVersion? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorUpdatedWebhookVersion? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorTrustLevelChangedWebhookVersion? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AuthorActionWebhookVersion? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemNewWebhookVersion? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemResolvedWebhookVersion? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemActionWebhookVersion? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemRejectedWebhookVersion? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.QueueItemAllowedWebhookVersion? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignPausedWebhookVersion? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignResumedWebhookVersion? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BrandBlockedWebhookVersion? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.BrandEnabledWebhookVersion? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterNewWebhookVersion? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterAllowedWebhookVersion? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignClusterRejectedWebhookVersion? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignNewBrandNameWebhookVersion? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.CampaignNewWebsiteWebhookVersion? Type573 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::ModerationAPI.AnyOf<string, double?, bool?, global::System.Collections.Generic.List<string>>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.QueueItemLabel>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.QueueItemLabelMatche>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::ModerationAPI.RuleConditionItem>>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.RuleConditionItem>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.RuleFieldOperator>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.PublicQueueItemLabelsVariant1Item>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.PublicQueueItemLabelsVariant1ItemMatche>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.VoiceStartFrameTrack>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.AnyOf<string, double?>>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ErrorIssue>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ActionsCreateRequestPossibleValue>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ActionsUpdateRequestPossibleValue>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.WebhooksPublicCreateRequestEventType>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.WebhooksPublicUpdateRequestEventType>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.UpdateChannelPoliciesRequestPolicie>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.UpdateChannelGuidelinesRequestGuideline>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.UpdateChannelWordlistsRequestWordlist>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::ModerationAPI.RuleCondition>>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.RuleCondition>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.SimulateRulesRequestRule>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.GetAnalyticsPoliciesResponsePolicie>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.GetAnalyticsAuthorsResponseAuthor>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.GetAnalyticsChannelsResponseChannel>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.GetAnalyticsVolumesResponseVolume>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.GetAnalyticsAutomationResponseRule>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.PublicAuthor>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.Queue>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.QueueViewOpenGetStatsResponseTopReviewer>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.QueueViewOpenGetStatsResponseTrendsDailyReviewCount>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.QueueItem>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ActionsListResponseDataItem>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ActionsListResponseDataItemPossibleValue>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ActionsCreateResponsePossibleValue>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ActionsGetResponsePossibleValue>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ActionsUpdateResponsePossibleValue>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.WebhooksPublicListResponseDataItem>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.WebhooksPublicListResponseDataItemEventType>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.WebhooksPublicCreateResponseEventType>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.WebhooksPublicGetResponseEventType>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.WebhooksPublicUpdateResponseEventType>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.WordlistListResponseDataItem>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.AnyOf<global::ModerationAPI.NewModerateModerateResponseRecommendationReasonCode?, string>>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.NewModerateModerateResponseRecommendationMatchedRule>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.NewModerateModerateResponseCampaignSignal>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.OneOf<global::ModerationAPI.NewModerateModerateResponsePolicieClassifierOutput, global::ModerationAPI.NewModerateModerateResponsePolicieEntityMatcherOutput>>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.NewModerateModerateResponsePolicieClassifierOutputLabel>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.NewModerateModerateResponsePolicieEntityMatcherOutputMatche>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<int>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.NewModerateModerateResponseError>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.Project>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.Channel>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ChannelPolicy>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ChannelGuideline>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ChannelWordlist>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.Rule>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.RuleField>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ListCampaignsResponseDataItem>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::ModerationAPI.ListBrandsResponseDataItem>? ListType61 { get; set; }
    }
}
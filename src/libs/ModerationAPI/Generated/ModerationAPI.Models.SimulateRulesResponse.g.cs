
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SimulateRulesResponse
    {
        /// <summary>
        /// What the sample got from the rules the channel ran at the time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actual")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.SimulateRulesResponseActual Actual { get; set; }

        /// <summary>
        /// What the sample would get from the rules you sent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulated")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.SimulateRulesResponseSimulated Simulated { get; set; }

        /// <summary>
        /// How many of the channel's recent requests were checked. 0 when it has none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampleSize")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SampleSize { get; set; }

        /// <summary>
        /// When the sampled requests were made.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeRange")]
        public global::ModerationAPI.SimulateRulesResponseTimeRange? TimeRange { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulateRulesResponse" /> class.
        /// </summary>
        /// <param name="actual">
        /// What the sample got from the rules the channel ran at the time.
        /// </param>
        /// <param name="simulated">
        /// What the sample would get from the rules you sent.
        /// </param>
        /// <param name="sampleSize">
        /// How many of the channel's recent requests were checked. 0 when it has none.
        /// </param>
        /// <param name="timeRange">
        /// When the sampled requests were made.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SimulateRulesResponse(
            global::ModerationAPI.SimulateRulesResponseActual actual,
            global::ModerationAPI.SimulateRulesResponseSimulated simulated,
            int sampleSize,
            global::ModerationAPI.SimulateRulesResponseTimeRange? timeRange)
        {
            this.Actual = actual ?? throw new global::System.ArgumentNullException(nameof(actual));
            this.Simulated = simulated ?? throw new global::System.ArgumentNullException(nameof(simulated));
            this.SampleSize = sampleSize;
            this.TimeRange = timeRange;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulateRulesResponse" /> class.
        /// </summary>
        public SimulateRulesResponse()
        {
        }

    }
}
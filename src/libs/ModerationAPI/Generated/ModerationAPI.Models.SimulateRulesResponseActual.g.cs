
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// What the sample got from the rules the channel ran at the time.
    /// </summary>
    public sealed partial class SimulateRulesResponseActual
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Allow { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("review")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Review { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reject")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Reject { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulateRulesResponseActual" /> class.
        /// </summary>
        /// <param name="allow"></param>
        /// <param name="review"></param>
        /// <param name="reject"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SimulateRulesResponseActual(
            int allow,
            int review,
            int reject)
        {
            this.Allow = allow;
            this.Review = review;
            this.Reject = reject;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulateRulesResponseActual" /> class.
        /// </summary>
        public SimulateRulesResponseActual()
        {
        }

    }
}
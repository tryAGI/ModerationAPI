
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// What the registration declared about the content. `null` means not known.
    /// </summary>
    public sealed partial class ListCampaignsResponseDataItemDeclared
    {
        /// <summary>
        /// The campaign sends links.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("links")]
        public bool? Links { get; set; }

        /// <summary>
        /// The campaign sends phone numbers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phoneNumbers")]
        public bool? PhoneNumbers { get; set; }

        /// <summary>
        /// The campaign sends loan offers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lending")]
        public bool? Lending { get; set; }

        /// <summary>
        /// The campaign sends age-gated content.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ageGated")]
        public bool? AgeGated { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCampaignsResponseDataItemDeclared" /> class.
        /// </summary>
        /// <param name="links">
        /// The campaign sends links.
        /// </param>
        /// <param name="phoneNumbers">
        /// The campaign sends phone numbers.
        /// </param>
        /// <param name="lending">
        /// The campaign sends loan offers.
        /// </param>
        /// <param name="ageGated">
        /// The campaign sends age-gated content.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListCampaignsResponseDataItemDeclared(
            bool? links,
            bool? phoneNumbers,
            bool? lending,
            bool? ageGated)
        {
            this.Links = links;
            this.PhoneNumbers = phoneNumbers;
            this.Lending = lending;
            this.AgeGated = ageGated;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCampaignsResponseDataItemDeclared" /> class.
        /// </summary>
        public ListCampaignsResponseDataItemDeclared()
        {
        }

    }
}
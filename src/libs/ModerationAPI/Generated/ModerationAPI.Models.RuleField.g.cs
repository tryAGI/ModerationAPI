
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RuleField
    {
        /// <summary>
        /// The value for `field` in a condition.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Field { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Label { get; set; }

        /// <summary>
        /// What the field belongs to, for example a policy or "Author".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Group { get; set; }

        /// <summary>
        /// The kind of value. Numbers are 0 to 1 scores unless `format` is `integer`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::ModerationAPI.JsonConverters.RuleFieldTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::ModerationAPI.RuleFieldType Type { get; set; }

        /// <summary>
        /// `integer` for plain counts, such as days or redirects.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        public global::ModerationAPI.RuleFieldFormat? Format { get; set; }

        /// <summary>
        /// The operators this field takes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operators")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::ModerationAPI.RuleFieldOperator> Operators { get; set; }

        /// <summary>
        /// For enums: the values the field can have.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("values")]
        public global::System.Collections.Generic.IList<string>? Values { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleField" /> class.
        /// </summary>
        /// <param name="field">
        /// The value for `field` in a condition.
        /// </param>
        /// <param name="label"></param>
        /// <param name="group">
        /// What the field belongs to, for example a policy or "Author".
        /// </param>
        /// <param name="type">
        /// The kind of value. Numbers are 0 to 1 scores unless `format` is `integer`.
        /// </param>
        /// <param name="operators">
        /// The operators this field takes.
        /// </param>
        /// <param name="format">
        /// `integer` for plain counts, such as days or redirects.
        /// </param>
        /// <param name="values">
        /// For enums: the values the field can have.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RuleField(
            string field,
            string label,
            string group,
            global::ModerationAPI.RuleFieldType type,
            global::System.Collections.Generic.IList<global::ModerationAPI.RuleFieldOperator> operators,
            global::ModerationAPI.RuleFieldFormat? format,
            global::System.Collections.Generic.IList<string>? values)
        {
            this.Field = field ?? throw new global::System.ArgumentNullException(nameof(field));
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.Group = group ?? throw new global::System.ArgumentNullException(nameof(group));
            this.Type = type;
            this.Format = format;
            this.Operators = operators ?? throw new global::System.ArgumentNullException(nameof(operators));
            this.Values = values;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleField" /> class.
        /// </summary>
        public RuleField()
        {
        }

    }
}
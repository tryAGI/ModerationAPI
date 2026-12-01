#nullable enable

namespace ModerationAPI.JsonConverters
{
    /// <inheritdoc />
    public sealed class PublicCampaignClusterEventClusterPurposeVerdictNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::ModerationAPI.PublicCampaignClusterEventClusterPurposeVerdict?>
    {
        /// <inheritdoc />
        public override global::ModerationAPI.PublicCampaignClusterEventClusterPurposeVerdict? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::ModerationAPI.PublicCampaignClusterEventClusterPurposeVerdictExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::ModerationAPI.PublicCampaignClusterEventClusterPurposeVerdict)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::ModerationAPI.PublicCampaignClusterEventClusterPurposeVerdict?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::ModerationAPI.PublicCampaignClusterEventClusterPurposeVerdict? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::ModerationAPI.PublicCampaignClusterEventClusterPurposeVerdictExtensions.ToValueString(value.Value));
            }
        }
    }
}

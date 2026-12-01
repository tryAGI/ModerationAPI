
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// The action when no rule matches.
    /// </summary>
    public enum ManagementChannelsUpdateRequestRuleDefaultAction
    {
        /// <summary>
        ///
        /// </summary>
        Allow,
        /// <summary>
        ///
        /// </summary>
        Reject,
        /// <summary>
        ///
        /// </summary>
        Review,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ManagementChannelsUpdateRequestRuleDefaultActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ManagementChannelsUpdateRequestRuleDefaultAction value)
        {
            return value switch
            {
                ManagementChannelsUpdateRequestRuleDefaultAction.Allow => "allow",
                ManagementChannelsUpdateRequestRuleDefaultAction.Reject => "reject",
                ManagementChannelsUpdateRequestRuleDefaultAction.Review => "review",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ManagementChannelsUpdateRequestRuleDefaultAction? ToEnum(string value)
        {
            return value switch
            {
                "allow" => ManagementChannelsUpdateRequestRuleDefaultAction.Allow,
                "reject" => ManagementChannelsUpdateRequestRuleDefaultAction.Reject,
                "review" => ManagementChannelsUpdateRequestRuleDefaultAction.Review,
                _ => null,
            };
        }
    }
}
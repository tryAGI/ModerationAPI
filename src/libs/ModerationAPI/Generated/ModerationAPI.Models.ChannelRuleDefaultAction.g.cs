
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// The action when no rule matches.
    /// </summary>
    public enum ChannelRuleDefaultAction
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
    public static class ChannelRuleDefaultActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChannelRuleDefaultAction value)
        {
            return value switch
            {
                ChannelRuleDefaultAction.Allow => "allow",
                ChannelRuleDefaultAction.Reject => "reject",
                ChannelRuleDefaultAction.Review => "review",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChannelRuleDefaultAction? ToEnum(string value)
        {
            return value switch
            {
                "allow" => ChannelRuleDefaultAction.Allow,
                "reject" => ChannelRuleDefaultAction.Reject,
                "review" => ChannelRuleDefaultAction.Review,
                _ => null,
            };
        }
    }
}
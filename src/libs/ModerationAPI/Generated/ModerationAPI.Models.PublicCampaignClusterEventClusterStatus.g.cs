
#nullable enable

namespace ModerationAPI
{
    /// <summary>
    /// `pending`: no person decided yet. `baseline`: what the campaign is expected to send.
    /// </summary>
    public enum PublicCampaignClusterEventClusterStatus
    {
        /// <summary>
        ///
        /// </summary>
        Allowed,
        /// <summary>
        /// no person decided yet. `baseline`: what the campaign is expected to send.
        /// </summary>
        Baseline,
        /// <summary>
        /// no person decided yet. `baseline`: what the campaign is expected to send.
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicCampaignClusterEventClusterStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicCampaignClusterEventClusterStatus value)
        {
            return value switch
            {
                PublicCampaignClusterEventClusterStatus.Allowed => "allowed",
                PublicCampaignClusterEventClusterStatus.Baseline => "baseline",
                PublicCampaignClusterEventClusterStatus.Pending => "pending",
                PublicCampaignClusterEventClusterStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicCampaignClusterEventClusterStatus? ToEnum(string value)
        {
            return value switch
            {
                "allowed" => PublicCampaignClusterEventClusterStatus.Allowed,
                "baseline" => PublicCampaignClusterEventClusterStatus.Baseline,
                "pending" => PublicCampaignClusterEventClusterStatus.Pending,
                "rejected" => PublicCampaignClusterEventClusterStatus.Rejected,
                _ => null,
            };
        }
    }
}
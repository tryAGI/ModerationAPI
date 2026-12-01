#nullable enable

namespace ModerationAPI
{
    public partial interface IRulesClient
    {
        /// <summary>
        /// Create a rule<br/>
        /// Add a rule to a channel. Get the rule fields first: each condition's `field` must be one of them, with an operator it takes and a value it can have. Try a rule with Simulate rules before you create it. Without a `priority` the rule runs after the channel's other rules. Needs the `channels:write` permission.
        /// </summary>
        /// <param name="id">
        /// The ID of the channel.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ModerationAPI.ApiException"></exception>
        /// <remarks>
        /// import { ModerationApi } from "@moderation-api/sdk";<br/>
        /// const moderationApi = new ModerationApi({<br/>
        ///   secretKey: process.env["MODAPI_SECRET_KEY"] ?? "",<br/>
        /// });<br/>
        /// async function run() {<br/>
        ///   const result = await moderationApi.rules.create("&lt;id&gt;", {<br/>
        ///     name: "Reject severe toxicity",<br/>
        ///     conditions: [<br/>
        ///       [<br/>
        ///         {<br/>
        ///           field: "policy.toxicity.score",<br/>
        ///           operator: "gte",<br/>
        ///           value: 0.9,<br/>
        ///         },<br/>
        ///       ],<br/>
        ///     ],<br/>
        ///     action: "reject",<br/>
        ///   });<br/>
        ///   console.log(result);<br/>
        /// }<br/>
        /// run();
        /// </remarks>
        global::System.Threading.Tasks.Task<global::ModerationAPI.Rule> CreateAsync(
            string id,

            global::ModerationAPI.CreateRuleRequest request,
            string? projectId = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a rule<br/>
        /// Add a rule to a channel. Get the rule fields first: each condition's `field` must be one of them, with an operator it takes and a value it can have. Try a rule with Simulate rules before you create it. Without a `priority` the rule runs after the channel's other rules. Needs the `channels:write` permission.
        /// </summary>
        /// <param name="id">
        /// The ID of the channel.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ModerationAPI.ApiException"></exception>
        /// <remarks>
        /// import { ModerationApi } from "@moderation-api/sdk";<br/>
        /// const moderationApi = new ModerationApi({<br/>
        ///   secretKey: process.env["MODAPI_SECRET_KEY"] ?? "",<br/>
        /// });<br/>
        /// async function run() {<br/>
        ///   const result = await moderationApi.rules.create("&lt;id&gt;", {<br/>
        ///     name: "Reject severe toxicity",<br/>
        ///     conditions: [<br/>
        ///       [<br/>
        ///         {<br/>
        ///           field: "policy.toxicity.score",<br/>
        ///           operator: "gte",<br/>
        ///           value: 0.9,<br/>
        ///         },<br/>
        ///       ],<br/>
        ///     ],<br/>
        ///     action: "reject",<br/>
        ///   });<br/>
        ///   console.log(result);<br/>
        /// }<br/>
        /// run();
        /// </remarks>
        global::System.Threading.Tasks.Task<global::ModerationAPI.AutoSDKHttpResponse<global::ModerationAPI.Rule>> CreateAsResponseAsync(
            string id,

            global::ModerationAPI.CreateRuleRequest request,
            string? projectId = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a rule<br/>
        /// Add a rule to a channel. Get the rule fields first: each condition's `field` must be one of them, with an operator it takes and a value it can have. Try a rule with Simulate rules before you create it. Without a `priority` the rule runs after the channel's other rules. Needs the `channels:write` permission.
        /// </summary>
        /// <param name="id">
        /// The ID of the channel.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="key">
        /// Names the rule; results show `rule:&lt;key&gt;` in `recommendation.reason_codes` when it decides. Unique in the channel. Defaults to the name in lowercase with dashes.
        /// </param>
        /// <param name="name">
        /// A short name, for example "Reject severe toxicity".
        /// </param>
        /// <param name="description">
        /// One sentence on what the rule is for.
        /// </param>
        /// <param name="priority">
        /// The order rules run in: lower runs first. Defaults to after the channel's other rules.
        /// </param>
        /// <param name="enabled">
        /// Whether the rule runs. Defaults to true.
        /// </param>
        /// <param name="conditions">
        /// The conditions, as one group: every condition in it must match (AND). Write it as a list in a list: `[[{ "field": "policy.toxicity.score", "operator": "gte", "value": 0.9 }]]`. For "this or that", make one rule for each.
        /// </param>
        /// <param name="action">
        /// What content gets when the rule matches: `allow`, `review` or `reject`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ModerationAPI.Rule> CreateAsync(
            string id,
            string name,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ModerationAPI.RuleCondition>> conditions,
            global::ModerationAPI.CreateRuleRequestAction action,
            string? projectId = default,
            string? key = default,
            string? description = default,
            int? priority = default,
            bool? enabled = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
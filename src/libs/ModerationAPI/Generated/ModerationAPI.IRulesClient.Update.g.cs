#nullable enable

namespace ModerationAPI
{
    public partial interface IRulesClient
    {
        /// <summary>
        /// Update a rule<br/>
        /// Change a rule. Fields you leave out keep their value; the `key` never changes. `enabled: false` turns the rule off and keeps it. New conditions are checked like in Create a rule. Needs the `channels:write` permission.
        /// </summary>
        /// <param name="id">
        /// The ID of the rule. Its `key` does not change: past results name the rule by it.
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
        ///   const result = await moderationApi.rules.update("&lt;id&gt;", {<br/>
        ///     enabled: false,<br/>
        ///   });<br/>
        ///   console.log(result);<br/>
        /// }<br/>
        /// run();
        /// </remarks>
        global::System.Threading.Tasks.Task<global::ModerationAPI.Rule> UpdateAsync(
            string id,

            global::ModerationAPI.UpdateRuleRequest request,
            string? projectId = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a rule<br/>
        /// Change a rule. Fields you leave out keep their value; the `key` never changes. `enabled: false` turns the rule off and keeps it. New conditions are checked like in Create a rule. Needs the `channels:write` permission.
        /// </summary>
        /// <param name="id">
        /// The ID of the rule. Its `key` does not change: past results name the rule by it.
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
        ///   const result = await moderationApi.rules.update("&lt;id&gt;", {<br/>
        ///     enabled: false,<br/>
        ///   });<br/>
        ///   console.log(result);<br/>
        /// }<br/>
        /// run();
        /// </remarks>
        global::System.Threading.Tasks.Task<global::ModerationAPI.AutoSDKHttpResponse<global::ModerationAPI.Rule>> UpdateAsResponseAsync(
            string id,

            global::ModerationAPI.UpdateRuleRequest request,
            string? projectId = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a rule<br/>
        /// Change a rule. Fields you leave out keep their value; the `key` never changes. `enabled: false` turns the rule off and keeps it. New conditions are checked like in Create a rule. Needs the `channels:write` permission.
        /// </summary>
        /// <param name="id">
        /// The ID of the rule. Its `key` does not change: past results name the rule by it.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="name">
        /// A short name, for example "Reject severe toxicity".
        /// </param>
        /// <param name="description">
        /// One sentence on what the rule is for.
        /// </param>
        /// <param name="priority">
        /// The order rules run in: lower runs first.
        /// </param>
        /// <param name="enabled">
        /// False turns the rule off and keeps it. Delete a rule to remove it.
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
        global::System.Threading.Tasks.Task<global::ModerationAPI.Rule> UpdateAsync(
            string id,
            string? projectId = default,
            string? name = default,
            string? description = default,
            int? priority = default,
            bool? enabled = default,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::ModerationAPI.RuleCondition>>? conditions = default,
            global::ModerationAPI.UpdateRuleRequestAction? action = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
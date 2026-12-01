#nullable enable

namespace ModerationAPI
{
    public partial interface IRulesClient
    {
        /// <summary>
        /// Simulate rules<br/>
        /// Run a set of rules over the channel's recent requests and compare the actions with what those requests got. Nothing is saved. The rules are checked like in Create a rule, so a mistake fails here. Use it to check a rule before you create or change it. Needs the `channels:read` permission.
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
        ///   const result = await moderationApi.rules.simulate("&lt;id&gt;", {<br/>
        ///     rules: [<br/>
        ///       {<br/>
        ///         name: "Reject severe toxicity",<br/>
        ///         conditions: [<br/>
        ///           [<br/>
        ///             {<br/>
        ///               field: "policy.toxicity.score",<br/>
        ///               operator: "gte",<br/>
        ///               value: 0.9,<br/>
        ///             },<br/>
        ///           ],<br/>
        ///         ],<br/>
        ///         action: "reject",<br/>
        ///       },<br/>
        ///     ],<br/>
        ///   });<br/>
        ///   console.log(result);<br/>
        /// }<br/>
        /// run();
        /// </remarks>
        global::System.Threading.Tasks.Task<global::ModerationAPI.SimulateRulesResponse> SimulateAsync(
            string id,

            global::ModerationAPI.SimulateRulesRequest request,
            string? projectId = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Simulate rules<br/>
        /// Run a set of rules over the channel's recent requests and compare the actions with what those requests got. Nothing is saved. The rules are checked like in Create a rule, so a mistake fails here. Use it to check a rule before you create or change it. Needs the `channels:read` permission.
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
        ///   const result = await moderationApi.rules.simulate("&lt;id&gt;", {<br/>
        ///     rules: [<br/>
        ///       {<br/>
        ///         name: "Reject severe toxicity",<br/>
        ///         conditions: [<br/>
        ///           [<br/>
        ///             {<br/>
        ///               field: "policy.toxicity.score",<br/>
        ///               operator: "gte",<br/>
        ///               value: 0.9,<br/>
        ///             },<br/>
        ///           ],<br/>
        ///         ],<br/>
        ///         action: "reject",<br/>
        ///       },<br/>
        ///     ],<br/>
        ///   });<br/>
        ///   console.log(result);<br/>
        /// }<br/>
        /// run();
        /// </remarks>
        global::System.Threading.Tasks.Task<global::ModerationAPI.AutoSDKHttpResponse<global::ModerationAPI.SimulateRulesResponse>> SimulateAsResponseAsync(
            string id,

            global::ModerationAPI.SimulateRulesRequest request,
            string? projectId = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Simulate rules<br/>
        /// Run a set of rules over the channel's recent requests and compare the actions with what those requests got. Nothing is saved. The rules are checked like in Create a rule, so a mistake fails here. Use it to check a rule before you create or change it. Needs the `channels:read` permission.
        /// </summary>
        /// <param name="id">
        /// The ID of the channel.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="rules">
        /// The full set of rules to try, in place of the channel's rules. To try one new rule, send the channel's current rules plus the new one.
        /// </param>
        /// <param name="evaluationMode">
        /// How the rules combine. Defaults to the channel's `ruleEvaluationMode`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ModerationAPI.SimulateRulesResponse> SimulateAsync(
            string id,
            global::System.Collections.Generic.IList<global::ModerationAPI.SimulateRulesRequestRule> rules,
            string? projectId = default,
            global::ModerationAPI.SimulateRulesRequestEvaluationMode? evaluationMode = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
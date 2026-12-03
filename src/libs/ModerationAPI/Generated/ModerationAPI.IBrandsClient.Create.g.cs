#nullable enable

namespace ModerationAPI
{
    public partial interface IBrandsClient
    {
        /// <summary>
        /// Create a brand<br/>
        /// Create a brand with its name. A moderation request or a campaign with an unknown brand ID also creates the brand, but with no name. Create the brand first to show its name in the dashboard and in the brand endpoints.
        /// </summary>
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
        ///   const result = await moderationApi.brands.create({<br/>
        ///     id: "BQ4N8ZR",<br/>
        ///     name: "Nordic Parcel",<br/>
        ///   });<br/>
        ///   console.log(result);<br/>
        /// }<br/>
        /// run();
        /// </remarks>
        global::System.Threading.Tasks.Task<global::ModerationAPI.CreateBrandResponse> CreateAsync(

            global::ModerationAPI.CreateBrandRequest request,
            string? projectId = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a brand<br/>
        /// Create a brand with its name. A moderation request or a campaign with an unknown brand ID also creates the brand, but with no name. Create the brand first to show its name in the dashboard and in the brand endpoints.
        /// </summary>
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
        ///   const result = await moderationApi.brands.create({<br/>
        ///     id: "BQ4N8ZR",<br/>
        ///     name: "Nordic Parcel",<br/>
        ///   });<br/>
        ///   console.log(result);<br/>
        /// }<br/>
        /// run();
        /// </remarks>
        global::System.Threading.Tasks.Task<global::ModerationAPI.AutoSDKHttpResponse<global::ModerationAPI.CreateBrandResponse>> CreateAsResponseAsync(

            global::ModerationAPI.CreateBrandRequest request,
            string? projectId = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a brand<br/>
        /// Create a brand with its name. A moderation request or a campaign with an unknown brand ID also creates the brand, but with no name. Create the brand first to show its name in the dashboard and in the brand endpoints.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="id">
        /// Your ID for the brand, for example the TCR brand ID.
        /// </param>
        /// <param name="name">
        /// The name of the brand.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ModerationAPI.CreateBrandResponse> CreateAsync(
            string id,
            string? projectId = default,
            string? name = default,
            global::ModerationAPI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
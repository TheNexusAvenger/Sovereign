using System.Net.Http;
using System.Threading.Tasks;
using Bouncer.Web.Client;
using Bouncer.Web.Client.Shim;
using Sovereign.Core.Configuration;
using Sovereign.Core.Web.Client.Response;

namespace Sovereign.Core.Web.Client;

public class RobloxUserProfileClient
{
    /// <summary>
    /// Roblox Open Cloud client to send caching requests.
    /// </summary>
    private readonly RobloxOpenCloudClient _robloxClient;
    
    /// <summary>
    /// Roblox Open Cloud API key.
    /// </summary>
    public new string? OpenCloudApiKey {
        get => this._robloxClient.OpenCloudApiKey;
        set => this._robloxClient.OpenCloudApiKey = value;
    }
    
    /// <summary>
    /// Caching HTTP client used for caching clients.
    /// </summary>
    private static readonly IHttpClient CachingHttpClient = new CachingHttpClient();

    /// <summary>
    /// Version of the RobloxUserProfileClient with no caching.
    /// </summary>
    public static RobloxUserProfileClient NonCachingClient => new RobloxUserProfileClient(new HttpClientImpl());
    
    /// <summary>
    /// Creates a Roblox User Profile Client client.
    /// </summary>
    /// <param name="httpClient">HTTP client to send requests with.</param>
    public RobloxUserProfileClient(IHttpClient httpClient)
    {
        this._robloxClient = new RobloxOpenCloudClient(httpClient);
    }

    /// <summary>
    /// Returns a RobloxUserProfileClient with caching.
    /// </summary>
    /// <param name="apiKeyName">Name of the Open Cloud API key.</param>
    /// <returns>A RobloxUserProfileClient with caching.</returns>
    public static async Task<RobloxUserProfileClient> GetCachingClientAsync(string? apiKeyName)
    {
        var client = new RobloxUserProfileClient(CachingHttpClient);
        client.OpenCloudApiKey = await ApiKeyConfiguration.GetOpenCloudApiKeyAsync(apiKeyName);
        return client;
    }

    /// <summary>
    /// Returns a RobloxUserProfileClient with no caching.
    /// </summary>
    /// <param name="apiKeyName">Name of the Open Cloud API key.</param>
    /// <returns>A RobloxUserProfileClient with no caching.</returns>
    public static async Task<RobloxUserProfileClient> GetNonCachingClientAsync(string? apiKeyName)
    {
        var client = new RobloxUserProfileClient(new HttpClientImpl());
        client.OpenCloudApiKey = await ApiKeyConfiguration.GetOpenCloudApiKeyAsync(apiKeyName);
        return client;
    }

    /// <summary>
    /// Fetches the Roblox user profile.
    /// The information is not cached due to the use case in the Discord bot relying on not caching.
    /// </summary>
    /// <param name="robloxUserId">Roblox user id to get.</param>
    /// <returns>User profile for the user id.</returns>
    public async Task<UserProfileResponse> GetRobloxProfileAsync(long robloxUserId)
    {
        return await this._robloxClient.RequestAsync(HttpMethod.Get, 
            $"https://apis.roblox.com/cloud/v2/users/{robloxUserId}",
            UserProfileResponseJsonContext.Default.UserProfileResponse);
    }
}
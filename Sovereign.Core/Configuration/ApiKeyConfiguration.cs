using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Bouncer.Diagnostic;

namespace Sovereign.Core.Configuration;

public class ApiKeyConfiguration
{
    /// <summary>
    /// Open Cloud API keys used by domains.
    /// </summary>
    public Dictionary<string, string> OpenCloudApiKeys = new Dictionary<string, string>();

    /// <summary>
    /// Returns the Open Cloud API key for a name.
    /// </summary>
    /// <param name="name">Name of the API key.</param>
    /// <returns></returns>
    public static async Task<string?> GetOpenCloudApiKeyAsync(string? name)
    {
        // Return if no name is provided.
        if (name == null)
        {
            Logger.Debug("No Open Cloud API key name was provided.");
            return null;
        }
        
        // Get the configuration path.
        var configurationPath = "api-keys.json";
        var programConfigurationPath = Environment.GetEnvironmentVariable("CONFIGURATION_FILE_LOCATION");
        if (programConfigurationPath != null)
        {
            configurationPath = Path.Combine(Path.GetDirectoryName(programConfigurationPath)!, configurationPath);
        }
        
        // Warn if no configuration exists.
        if (!File.Exists(configurationPath))
        {
            Logger.Warn($"Attempting to get open Cloud API key \"{name}\" but the file doesn't exist: {configurationPath}");
            return null;
        }
        
        // Read the configuration file.
        var apiKeys = JsonSerializer.Deserialize<ApiKeyConfiguration>(await File.ReadAllTextAsync(configurationPath),
            ApiKeyConfigurationJsonContext.Default.ApiKeyConfiguration)!;
        if (!apiKeys.OpenCloudApiKeys.TryGetValue(name, out var openCloudApiKey))
        {
            Logger.Warn($"Attempting to get open Cloud API key \"{name}\" but doesn't exist.");
            return null;
        }
        return  openCloudApiKey;
    }
}

[JsonSerializable(typeof(ApiKeyConfiguration))]
[JsonSourceGenerationOptions(WriteIndented = true, IncludeFields = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
public partial class ApiKeyConfigurationJsonContext : JsonSerializerContext
{
}
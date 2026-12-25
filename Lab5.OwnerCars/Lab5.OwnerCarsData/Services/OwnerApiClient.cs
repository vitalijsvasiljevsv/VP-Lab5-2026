using System.Text.Json;
using Lab5.OwnerCarsData.Interfaces;

namespace Lab5.OwnerCarsData.Services;

public class OwnerApiClient : IOwnerApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri(OwnerApiConstants.BaseAddress),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public async Task<T[]> GetItemsAsync<T>(string url) where T : class
    {
        using var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T[]>(json, JsonOptions) ?? Array.Empty<T>();
    }
}

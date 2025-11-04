using System.Text;
using System.Text.Json;
using Infrastructure.CrossCutting.Extensions;

namespace Infrastructure.CrossCutting.Helpers;

public static class HttpClientHelper
{
    private static readonly HttpClient Client = new();

    public static async Task Post<T>(string url, T contentValue)
    {
        var content = new StringContent(JsonSerializer.Serialize(contentValue), Encoding.UTF8, "application/json");
        var result = await Client.PostAsync(url, content);
        result.EnsureSuccessStatusCode();
    }

    public static async Task Put<T>(string url, T stringValue)
    {
        var content = new StringContent(JsonSerializer.Serialize(stringValue), Encoding.UTF8, "application/json");
        var result = await Client.PutAsync(url, content);
        result.EnsureSuccessStatusCode();
    }

    public static async Task<T?> Get<T>(string url)
    {
        var result = await Client.GetAsync(url);
        result.EnsureSuccessStatusCode();
        var resultContentString = await result.Content.ReadAsStringAsync();
        return resultContentString.DeserializeFromCamelCase<T>();
    }

    public static async Task Delete(string url)
    {
        var result = await Client.DeleteAsync(url);
        result.EnsureSuccessStatusCode();
    }
}
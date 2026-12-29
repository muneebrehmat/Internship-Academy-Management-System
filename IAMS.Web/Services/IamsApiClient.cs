using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using IAMS.Web.Models;

namespace IAMS.Web.Services;

// Calls the Web API and attaches the JWT stored in the session.
public class IamsApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _accessor;

    public IamsApiClient(HttpClient http, IHttpContextAccessor accessor)
    {
        _http = http;
        _accessor = accessor;
    }

    public Task<ApiResponse<T>> GetAsync<T>(string url)
    {
        return SendAsync<T>(HttpMethod.Get, url, null);
    }

    public Task<ApiResponse<T>> PostAsync<T>(string url, object? body)
    {
        return SendAsync<T>(HttpMethod.Post, url, JsonContent(body));
    }

    public Task<ApiResponse<T>> PutAsync<T>(string url, object? body)
    {
        return SendAsync<T>(HttpMethod.Put, url, JsonContent(body));
    }

    public async Task<ApiResponse<bool>> PostAsync(string url, object? body)
    {
        var result = await PostAsync<object>(url, body);
        return Copy(result);
    }

    public async Task<ApiResponse<bool>> PutAsync(string url, object? body)
    {
        var result = await PutAsync<object>(url, body);
        return Copy(result);
    }

    public Task<ApiResponse<T>> PostFormAsync<T>(string url, MultipartFormDataContent content)
    {
        return SendAsync<T>(HttpMethod.Post, url, content);
    }

    public async Task<ApiResponse<bool>> PostFormAsync(string url, MultipartFormDataContent content)
    {
        var result = await PostFormAsync<object>(url, content);
        return Copy(result);
    }

    public async Task<ApiResponse<byte[]>> DownloadAsync(string url)
    {
        var model = new ApiResponse<byte[]>();
        try
        {
            AddToken();
            using var response = await _http.GetAsync(url);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                model.Unauthorized = true;
                model.Error = "Please log in again.";
                return model;
            }

            if (!response.IsSuccessStatusCode)
            {
                model.Error = await ReadErrorAsync(response);
                return model;
            }

            model.Ok = true;
            model.Data = await response.Content.ReadAsByteArrayAsync();
            model.FileName = response.Content.Headers.ContentDisposition?.FileNameStar
                ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"');
            return model;
        }
        catch (HttpRequestException)
        {
            model.Error = "The API is not running. Start the IAMS.Api project and try again.";
            return model;
        }
    }

    private async Task<ApiResponse<T>> SendAsync<T>(HttpMethod method, string url, HttpContent? content)
    {
        var model = new ApiResponse<T>();
        try
        {
            AddToken();
            using var request = new HttpRequestMessage(method, url) { Content = content };
            using var response = await _http.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                model.Unauthorized = true;
                model.Error = "Please log in again.";
                return model;
            }

            if (!response.IsSuccessStatusCode)
            {
                model.Error = await ReadErrorAsync(response);
                return model;
            }

            model.Ok = true;
            var json = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(json))
            {
                model.Data = JsonSerializer.Deserialize<T>(json, JsonOptions);
            }

            return model;
        }
        catch (HttpRequestException)
        {
            model.Error = "The API is not running. Start the IAMS.Api project and try again.";
            return model;
        }
    }

    private void AddToken()
    {
        _http.DefaultRequestHeaders.Authorization = null;
        var token = _accessor.HttpContext?.Session.GetString(SessionKeys.Token);
        if (!string.IsNullOrEmpty(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    private static StringContent? JsonContent(object? body)
    {
        if (body == null)
        {
            return null;
        }

        var json = JsonSerializer.Serialize(body, JsonOptions);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        try
        {
            using var document = JsonDocument.Parse(text);
            if (document.RootElement.TryGetProperty("message", out var message))
            {
                return message.GetString() ?? "Request failed.";
            }
        }
        catch (JsonException)
        {
        }

        return "Request failed. Please try again.";
    }

    private static ApiResponse<bool> Copy<T>(ApiResponse<T> result)
    {
        return new ApiResponse<bool>
        {
            Ok = result.Ok,
            Unauthorized = result.Unauthorized,
            Error = result.Error
        };
    }
}

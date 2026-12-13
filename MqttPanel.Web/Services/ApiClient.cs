using System.Net.Http.Headers;
using System.Security.Claims;

namespace MqttPanel.Web.Services;

public class ApiClient : IApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http, IHttpContextAccessor context)
    {
        var token = context.HttpContext?.User.FindFirstValue("token");
        if (token != null) http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        _http = http;
    }

    public Task<T?> GetAsync<T>(string url) => _http.GetFromJsonAsync<T>(url);

    public Task<HttpResponseMessage> PostAsync<T>(string url, T body) => _http.PostAsJsonAsync(url, body);

    public Task DeleteAsync(string url) => _http.DeleteAsync(url);
}

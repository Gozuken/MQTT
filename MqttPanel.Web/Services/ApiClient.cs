namespace MqttPanel.Web.Services;

public class ApiClient(HttpClient http) : IApiClient
{
    public Task<T?> GetAsync<T>(string url) => http.GetFromJsonAsync<T>(url);

    public Task PostAsync<T>(string url, T body) => http.PostAsJsonAsync(url, body);

    public Task DeleteAsync(string url) => http.DeleteAsync(url);
}

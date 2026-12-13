namespace MqttPanel.Web.Services;

public interface IApiClient
{
    Task<T?> GetAsync<T>(string url);
    Task<HttpResponseMessage> PostAsync<T>(string url, T body);
    Task DeleteAsync(string url);
}

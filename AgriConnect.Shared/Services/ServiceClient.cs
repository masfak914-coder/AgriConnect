using System.Net.Http.Json;
namespace AgriConnect.Shared;
public class ServiceException(string message):Exception(message);
public class ServiceClient(HttpClient http, IReadOnlyDictionary<string, string> urls, string key)
{
    public async Task<T> Get<T>(string service, string path, Actor actor) => (await Send<T>(HttpMethod.Get, service, path, actor, null))!;
    public async Task<T> Post<T>(string service, string path, Actor actor, object body) => (await Send<T>(HttpMethod.Post, service, path, actor, body))!;
    public async Task<T> Put<T>(string service, string path, Actor actor, object body) => (await Send<T>(HttpMethod.Put, service, path, actor, body))!;
    public async Task<T> Delete<T>(string service, string path, Actor actor) => (await Send<T>(HttpMethod.Delete, service, path, actor, null))!;
    private async Task<T?> Send<T>(HttpMethod method, string service, string path, Actor actor, object? body)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        using var req = new HttpRequestMessage(method, urls[service].TrimEnd('/')+"/"+path.TrimStart('/'));
        req.Headers.Add("X-Internal-Key", key);
        req.Headers.Add("X-Actor", actor.Email);
        req.Headers.Add("X-Role", actor.Role);
        if (body != null)
            req.Content = JsonContent.Create(body);
        try
        {
            using var res = await http.SendAsync(req, timeout.Token);
            if (!res.IsSuccessStatusCode)
            {
                var detail = await res.Content.ReadAsStringAsync();
                try
                {
                    detail = System.Text.Json.JsonSerializer.Deserialize<ErrorMessage>(detail, new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    })?.Error ?? detail;
                }
                catch (System.Text.Json.JsonException)
                {
                }
                throw new ServiceException($"{service}: {(int)res.StatusCode} {detail}");
            }
            return await res.Content.ReadFromJsonAsync<T>();
        }
        catch (HttpRequestException)
        {
            throw new ServiceException($"{service} API is unavailable. Start all four APIs.");
        }
        catch (TaskCanceledException)
        {
            throw new ServiceException($"{service} API timed out.");
        }
        catch (System.Text.Json.JsonException)
        {
            throw new ServiceException($"{service} API returned an invalid response.");
        }
    }
}

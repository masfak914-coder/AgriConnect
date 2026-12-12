using AgriConnect.Shared;
namespace AgriConnect.Mvc.Services;

public static class ApiClientRegistration
{
    public static IServiceCollection AddAgriConnectApiClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient();
        services.AddScoped(sp => new ServiceClient(sp.GetRequiredService<IHttpClientFactory>().CreateClient(), configuration.GetSection("Services").Get<Dictionary<string, string>>()!, configuration["InternalApiKey"]!));
        return services;
    }
}

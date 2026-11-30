using HotelierProject.WebUI.Services.Abstract;
using HotelierProject.WebUI.Services.Concrete;

namespace HotelierProject.WebUI.Extensions;

public static class ServiceRegistrations
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        var rawUrl = configuration["BaseUrl"] ?? configuration["ApiSettings:BaseUrl"];
        var baseUrl = new Uri(rawUrl!);

        services.ConfigureHttpClientDefaults(builder =>
        {
            builder.ConfigureHttpClient(client => client.BaseAddress = baseUrl);
        });

        services.AddHttpClient<IStaffApiService, StaffApiService>();
        services.AddHttpClient<IRoomApiService, RoomApiService>();
        services.AddHttpClient<IServiceApiService, ServiceApiService>();
        services.AddHttpClient<ITestimonialApiService, TestimonialApiService>();
        services.AddHttpClient<ISubscribeApiService, SubscribeApiService>();
        services.AddHttpClient<IAuthApiService, AuthApiService>();
        
        return services;
    }
}
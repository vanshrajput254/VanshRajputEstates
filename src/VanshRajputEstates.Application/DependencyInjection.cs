using Microsoft.Extensions.DependencyInjection;
using VanshRajputEstates.Application.Interfaces;
using VanshRajputEstates.Application.Services;

namespace VanshRajputEstates.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IEnquiryService, EnquiryService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        return services;
    }
}

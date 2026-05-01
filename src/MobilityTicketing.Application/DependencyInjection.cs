using Microsoft.Extensions.DependencyInjection;
using MobilityTicketing.Application.Services;

namespace MobilityTicketing.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<TicketPurchaseService>();
        services.AddScoped<TicketValidationService>();
        services.AddScoped<JourneySearchService>();
        services.AddScoped<TimetableService>();
        services.AddScoped<ReportingService>();
        return services;
    }
}

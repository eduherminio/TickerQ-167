using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;
using TickerQ.DependencyInjection.Hosting;

namespace Lib;

public static class Extensions
{
    public static IServiceCollection AddTickerQ_Lib(this IServiceCollection services)
    {
        _ = services.AddTickerQ(opt => opt.AddDashboard());

        return services;
    }

    public static IHost UseTickerQ_Lib(this IHost host)
    {
        host.UseTickerQ();

        return host;
    }
}

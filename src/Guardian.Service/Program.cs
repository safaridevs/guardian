using Guardian.Service;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

Host.CreateDefaultBuilder(args)
    .UseWindowsService(options => options.ServiceName = "GuardianDNS")
    .ConfigureServices(services =>
    {
        services.AddHostedService<Worker>();
        services.AddSingleton<PolicyManager>();
        services.AddSingleton<DnsProxy>();
        services.AddSingleton<DnsEnforcer>();
        services.AddSingleton<ActivityLogger>();
    })
    .Build()
    .Run();
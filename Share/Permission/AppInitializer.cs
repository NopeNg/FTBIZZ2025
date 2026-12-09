using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
namespace Share.Permission
{
    public class AppInitializer : IHostedService
    {
        private readonly IServiceProvider _sp;
        public AppInitializer(IServiceProvider sp) => _sp = sp;

        public async Task StartAsync(CancellationToken ct)
        {
            using var scope = _sp.CreateScope();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            List<string>? whitelist = null;
            var ApiRouteMode = config["ApiRouteMode"] ?? "All";
            if (ApiRouteMode == "APIFMS")
            {
                whitelist = new() { "Fms" };
            }
            PermissionScanner.ScanAndInitialize(whitelist);
            
            var tasks = scope.ServiceProvider.GetServices<IStartupTask>();
            foreach (var task in tasks)
            {
                await task.ExecuteAsync(scope.ServiceProvider);
            }
            
        }
        public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
    }
}

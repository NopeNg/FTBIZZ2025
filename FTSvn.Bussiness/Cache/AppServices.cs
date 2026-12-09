using Microsoft.Extensions.DependencyInjection;
using Org.BouncyCastle.Asn1.Ocsp;
using Share.Permission;
using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Cache
{
    public static class AppServices
    {
        private static IServiceScopeFactory? _scopeFactory;
        private static void EnsureReady()
        {
            if (_scopeFactory == null)
                throw new InvalidOperationException("AppServices chưa được khởi tạo qua pipeline khởi động.");
        }
        public static void Initialize(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
            EnsureReady();
        }

        public static T Get<T>() where T : notnull
        {
            EnsureReady();
            using var scope = _scopeFactory!.CreateScope();
            return scope.ServiceProvider.GetRequiredService<T>();
        }
    }
    public class AppServicesTask : IStartupTask
    {
        public async Task ExecuteAsync(IServiceProvider sp)
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();

            // Khởi tạo ServiceLocator ngay từ tầng khởi động app
            AppServices.Initialize(scopeFactory);

            await Task.CompletedTask;
        }
    }
}

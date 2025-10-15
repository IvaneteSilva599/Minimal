using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Minimal.API.Domain.Services;
using Minimal.API.Tests.Mocks;

namespace Minimal.API.Tests.Helpers
{
    public static class SetupParaSQL
    {
        public const string PORT = "7116";
        public static TestContext? TestContext { get; private set; }
        public static WebApplicationFactory<Startup>? Factory { get; private set; }
        public static HttpClient? Client { get; private set; }

        public static void ClassInit(TestContext testContext)
        {
            TestContext = testContext;

            Factory = new WebApplicationFactory<Startup>()
                .WithWebHostBuilder(builder =>
                {
                    builder.UseSetting("https_port", PORT)
                           .UseEnvironment("Testing");

                    builder.ConfigureServices(services =>
                    {
                        services.AddScoped<IAdministradorService, AdministradorServiceMock>();
                    });
                });

            Client = Factory.CreateClient();
        }

        public static void ClassCleanup()
        {
            Client?.Dispose();
            Client = null;

            Factory?.Dispose();
            Factory = null;
        }
    }
}

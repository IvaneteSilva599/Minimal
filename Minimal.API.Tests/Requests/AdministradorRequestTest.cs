using Microsoft.VisualStudio.TestTools.UnitTesting;
using Minimal.API.Domain.DTOs;
using Minimal.API.Domain.ModelViews;
using Minimal.API.Tests.Helpers;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Minimal.API.Tests.Requests
{
    [TestClass]
    public class AdministradorRequestTest
    {
        private static HttpClient Client = default!;

        [ClassInitialize]
        public static void ClassInit(TestContext testContext)
        {
            SetupParaSQL.ClassInit(testContext);
            Client = SetupParaSQL.Client!;
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            SetupParaSQL.ClassCleanup();
        }

        [TestMethod]
        public async Task TestarLoginAdministrador()
        {
            var loginDTO = new LoginDTO
            {
                Email = "adm@teste.com",
                Senha = "123456"
            };

            var content = new StringContent(JsonSerializer.Serialize(loginDTO), Encoding.UTF8, "application/json");

            var response = await Client.PostAsync("/administradores/login", content);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadAsStringAsync();

            var admLogado = JsonSerializer.Deserialize<AdministradorLogado>(result, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.IsNotNull(admLogado?.Email);
            Assert.IsNotNull(admLogado?.Perfil);
            Assert.IsNotNull(admLogado?.Token);
        }
    }
}

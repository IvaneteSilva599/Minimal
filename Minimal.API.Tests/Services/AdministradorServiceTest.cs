using Microsoft.VisualStudio.TestTools.UnitTesting;
using Minimal.API.Domain.Entities;
using Minimal.API.Tests.Mocks;

namespace Minimal.API.Tests.Services
{
    [TestClass]
    public class AdministradorServiceTest
    {
        private AdministradorServiceMock service = new AdministradorServiceMock();

        [TestMethod]
        public void TestandoSalvarAdministrador()
        {
            var adm = new Administrador
            {
                Email = "teste@teste.com",
                Senha = "teste",
                Perfil = "Adm"
            };

            service.Incluir(adm);

            Assert.AreEqual(3, service.Todos(1).Count); 
        }

        [TestMethod]
        public void TestandoBuscaPorId()
        {
            var adm = service.BuscaPorId(1);

            Assert.IsNotNull(adm);
            Assert.AreEqual("adm@teste.com", adm?.Email);
            Assert.AreEqual("Adm", adm?.Perfil);
        }
    }
}

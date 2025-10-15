using Minimal.API.Domain.DTOs;
using Minimal.API.Domain.Entities;
using Minimal.API.Domain.Services;

namespace Minimal.API.Tests.Mocks
{
    public class AdministradorServiceMock : IAdministradorService
    {
        private static List<Administrador> administradores = new List<Administrador>()
        {
            new Administrador { Id = 1, Email = "adm@teste.com", Senha = "123456", Perfil = "Adm" },
            new Administrador { Id = 2, Email = "editor@teste.com", Senha = "123456", Perfil = "Editor" }
        };

        public Administrador? BuscaPorId(int id)
        {
            return administradores.Find(a => a.Id == id);
        }

        public Administrador Incluir(Administrador administrador)
        {
            administrador.Id = administradores.Count + 1;
            administradores.Add(administrador);
            return administrador;
        }

        public Administrador? Login(LoginDTO loginDTO)
        {
            return administradores.Find(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha);
        }

        public List<Administrador> Todos(int? pagina)
        {
            return administradores;
        }
    }
}

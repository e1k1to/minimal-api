using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using minimal_api.Dominio.Entidades;
using minimal_api.Dominio.Servicos;
using minimal_api.Infraestrutura.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Domain.Servicos
{
    [TestClass]
    public sealed class AdministradorRequestTest
    {
        private DbContexto CriarContexto()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            var configuration = builder.Build();

            return new DbContexto(configuration);
        }
        [TestMethod]
        public void TestandoSalvarAdministrador()
        {
            //arrange
            var contexto = CriarContexto();
            contexto.Database.ExecuteSqlRaw("TRUNCATE TABLE Administradores");

            var adm = new Administrador();
            adm.Email = "teste@teste.com";
            adm.Senha = "teste";
            adm.Perfil = "adm";
            var administradorServico = new AdministradorServico(contexto);

            //act
            administradorServico.Incluir(adm);
            var admin = administradorServico.BuscaPorId(adm.Id);


            //assert
            Assert.AreEqual(1, admin.Id);

        }
    }
}

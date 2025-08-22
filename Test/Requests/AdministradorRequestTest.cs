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
using Helpers;
using minimal_api.Dominio.DTOs;
using System.Text.Json;
using minimal_api.Dominio.ModelViews;
using System.Net;

namespace Test.Requests
{
    [TestClass]
    public sealed class AdministradorRequestTest
    {
        [ClassInitialize]
        public static void ClassInit(TestContext testContext)
        {
            Setup.ClassInit(testContext);
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            Setup.ClassCleanup();
        }


        [TestMethod]
        public async Task TestarGetSetPropriedades()
        {
            //arrange
            var logindto = new LoginDTO
            {
                Email = "adm@teste.com",
                Senha = "123456"
            };
            var content = new StringContent(JsonSerializer.Serialize(logindto), Encoding.UTF8, "Application/json");


            //act
            var response = await Setup.client.PostAsync("/administradores/login", content);
            

            //assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = await response.Content.ReadAsStringAsync();
            var admLogado = JsonSerializer.Deserialize<AdmLogado>(result, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.IsNotNull(admLogado?.Email ?? "");
            Assert.IsNotNull(admLogado?.Perfil ?? "");
            Assert.IsNotNull(admLogado?.Token ?? "");

        }
    }
}

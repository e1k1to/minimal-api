using minimal_api.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Domain.Entidades
{
    [TestClass]
    public sealed class AdministradorTest
    {
        [TestMethod]
        public void TestarGetSetPropriedades()
        {
            //arrange
            var adm = new Administrador();

            //act
            adm.Id = 1;
            adm.Email = "teste@teste.com";
            adm.Senha = "teste";
            adm.Perfil = "adm";

            //assert
            Assert.AreEqual(1, adm.Id);
            Assert.AreEqual("teste@teste.com", adm.Email);
            Assert.AreEqual("teste", adm.Senha);
            Assert.AreEqual("adm", adm.Perfil);
        }
    }
}


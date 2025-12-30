using Microsoft.VisualStudio.TestTools.UnitTesting;
using BO;
using Dados;
using Regras;
using System;
using System.IO;

namespace TestesdoZoo
{
    [TestClass]
    public class AnimaisTests
    {
        private const string FicheiroTeste = "AnimaisTeste.bin";

        [TestMethod]
        public void CriarAnimal_Valido_DeveRetornarTrue()
        {
            // Arrange
            Animal a = new Animal(1, "Leão", "Panthera leo");
            
            // Act
            bool resultado = ControlaZoo.TentarCriarAnimal(a);

            // Assert
            Assert.IsTrue(resultado, "Animal válido nao criado corretamente.");
        }

        [TestMethod]
        public void ObterAnimal_Existente_DeveRetornarAnimal()
        {
            // Arrange
            Animal a = new Animal(2, "Tigre", "Panthera tigris");
            ControlaZoo.TentarCriarAnimal(a);

            // Act
            Animal resultado = ControlaZoo.TentarObterAnimal(2);

            // Assert
            Assert.IsNotNull(resultado, "Animal existente nao encontrado.");
            Assert.AreEqual("Tigre", resultado.Nome, "Nome do animal incorreto.");
        }

        [TestMethod]
        public void GuardarAnimais_DeveCriarFicheiro()
        {
            // Arrange
            Animal a1 = new Animal(3, "Elefante", "Loxodonta");
            ControlaZoo.TentarCriarAnimal(a1);

            // Act
            bool resultado = ControlaZoo.TentarGuardarAnimais(FicheiroTeste);

            // Assert
            Assert.IsTrue(resultado, "Falha ao guardar os animais");
            Assert.IsTrue(File.Exists(FicheiroTeste), "Ficheiro nao foi criado.");
        }

        // Exemplo de teste com DataRow (vários animais)
        [TestMethod]
        [DataRow(4, "Girafa", "Giraffa camelopardalis")]
        [DataRow(5, "Rinoceronte", "Rhinocerotidae")]
        [DataRow(6, "Zebra", "Equus zebra")]
        public void CriarVariosAnimais(int id, string nome, string especie)
        {
            // Arrange
            Animal a = new Animal(id, nome, especie);

            // Act
            bool resultado = ControlaZoo.TentarCriarAnimal(a);

            // Assert
            Assert.IsTrue(resultado, $"Animal {nome} nao foi criado corretamente.");
        }
    }
}

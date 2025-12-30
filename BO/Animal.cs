/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Animal.cs
 * Author    : Guilherme Costa
 * Created   : 06/11/2025 13:42:49
 * Updated   : 06/11/2025 13:42:49
 * Version   : 1.0
 * 
 * Description:
 * Representa um animal do zoológico, com atributos como nome, idade, tipo de alimentação, habitat. 
 * 
 * Notes:
 * Alguns atributos utilizam enums.
 * 
 * License:
 * MIT License
 **************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BO;
using Enums;

namespace BO
{
    /// <summary>
    /// Representa um animal do zoologico.
    /// </summary>
    [Serializable]
    public class Animal : IComparable<Animal>
    {
        #region Atributes
        int idAnimal;
        string nome;
        int idade;
        Genero genero;
        TipoAlimentacao tipoDeAlimentacao; //tipo alimentaçao(herbivoro...)
        TipoReproducao tipoDeReproducao; //tipo de reproduçao(ovipara,viviparo)
        TipoAmbiente tipoDeAmbiente; //tipo de ambiente(aquatico,terrestre...)
        TipoRelacaoHumano relacaoComHumano; //relaçao com o homem(domestico,selvagem)
        TipoAnimal tipoDeAnimal;//tipo animal(invertebrado ou vertebrado(mamifero,peixe,anfibio,reptil ...)
        string especie;
        float peso;
        float comprimento;
        string estadoSaude;//estado de saúde
        Habitat h;
        string origem;
        #endregion


        #region Methods

        /// <summary>
        /// Verifica se o animal é adulto.
        /// </summary>
        /// <returns>True se a idade for igual ou superior a idade adulta .</returns>
        public bool Adulto(int idadeanimal)
        {
            if (idadeanimal>=2)
            {
                return true;
            }
            return false;
        }

        public int CompareTo(Animal? other)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Constructors
        public Animal(int idanimal,string nome, int idade, Genero genero, TipoAlimentacao tipodeAlimentacao, TipoReproducao tipodeReproducao, TipoAmbiente tipodeAmbiente, TipoRelacaoHumano relacaocomHumano, TipoAnimal tipodeAnimal, string especie, float peso, float comprimento, string estadoSaude, Habitat h, string origem)
        {
            this.idAnimal = idanimal;
            this.nome = nome;
            this.idade = idade;
            this.genero = genero;
            tipoDeAlimentacao = tipodeAlimentacao;
            tipoDeReproducao = tipodeReproducao;
            tipoDeAmbiente = tipodeAmbiente;
            relacaoComHumano = relacaocomHumano;
            tipoDeAnimal = tipodeAnimal;
            this.especie = especie;
            this.peso = peso;
            this.comprimento = comprimento;
            this.estadoSaude = estadoSaude;
            this.h = h;
            this.origem = origem;
        }

        public Animal(int idanimal,string nome,string especie) 
        {
            this.idAnimal = idanimal;
            this.nome = nome;
            this.especie = especie;
        }
        #endregion

        #region Properties
        public int IdAnimal
        {
            get { return idAnimal; }
            set { idAnimal = value; }
        }
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        public int Idade
        {
            get { return idade; }
            set { idade = value; }
        }
        public Genero Genero
        {
            get { return genero; }
            set { genero = value; }
        }
        public TipoAlimentacao TipoDeAlimentacao
        {
            get { return tipoDeAlimentacao; }
            set { tipoDeAlimentacao = value; }
        }
        public TipoReproducao TipoDeReproducao
        {
            get { return tipoDeReproducao; }
            set { tipoDeReproducao = value; }
        }

        public TipoAmbiente TipoDeAmbiente
        {
            get { return tipoDeAmbiente; }
            set { tipoDeAmbiente = value; }
        }

        public TipoRelacaoHumano RelacaoComHumano
        {
            get { return relacaoComHumano; }
            set { relacaoComHumano = value; }
        }
        public TipoAnimal TipoDeAnimal
        {
            get { return tipoDeAnimal; }
            set { tipoDeAnimal = value; }
        }

        public string Especie
        {
            get { return especie; }
            set { especie = value; }
        }

        public float Peso
        {
            get { return peso; }
            set { peso = value; }
        }

        public float Comprimento
        {
            get { return comprimento; }
            set { comprimento = value; }
        }

        public string EstadoSaude
        {
            get { return estadoSaude; }
            set { estadoSaude = value; }
        }
        public Habitat Habitat
        {
            get { return h; }
            set { h = value; }
        }

        public string Origem
        {
            get { return origem; }
            set { origem = value; }
        }
        #endregion
    }
}

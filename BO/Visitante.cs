/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Visitante.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 16:06:10
 * Updated   : 08/11/2025 16:06:10
 * Version   : 1.0
 * 
 * Description:
 * Representa um visitante do zoológico, incluindo informações pessoais e os bilhetes adquiridos. 
 * 
 * Notes:
 * 
 * 
 * License:
 * MIT License
 **************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enums;

namespace BO
{
    /// <summary>
    /// Classe para representar um visitante do zoologico
    /// </summary>
    [Serializable]
    public class Visitante
    {
        #region Atributes
        string nome;
        int idVisitante;
        int idade;
        int contacto;
        TipoVisitante tipoDeVisitante;
        Dictionary<string, Bilhete> bilhetesObtidos;//estrutura que tem os bilhetes obtidos
        #endregion

        #region Methods
        /// <summary>
        /// Verifica se o visitante é maior de idade.
        /// </summary>
        /// <returns>Retorna true se o visitante tiver 18 anos ou mais senao false.</returns>
        public bool MaiorDeIdade()
        {
            if (idade>=18)
            {
                return true;
            }
            return false;
        }
        #endregion

        #region Constructors
        public Visitante(string nome, int idVisitante, int idade, int contacto, TipoVisitante tipodeVisitante)
        {
            this.nome = nome;
            this.idVisitante = idVisitante;
            this.idade = idade;
            this.contacto = contacto;
            tipoDeVisitante = tipodeVisitante;
        }
        #endregion

        #region Properties
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        public int IdVisitante
        {
            get { return idVisitante; }
            set { idVisitante = value; }
        }
        public int Idade
        {
            get { return idade; }
            set { idade = value; }
        }
        public int Contacto
        {
            get { return contacto; }
            set { contacto = value; }
        }
        public TipoVisitante TipoDeVisitante
        {
            get { return tipoDeVisitante; }
            set { tipoDeVisitante = value; }
        }
        #endregion
    }
}

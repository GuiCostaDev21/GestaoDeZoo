/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Bilhete.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 16:19:17
 * Updated   : 08/11/2025 16:19:17
 * Version   : 1.0
 * 
 * Description:
 * Representa bilhetes de entrada ou de espetáculos, associados a visitantes e eventos. 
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
using BO;
using Enums;

namespace BO
{
    /// <summary>
    /// Classe para representar bilhetes de entrada ou de espetáculos
    /// </summary>
    [Serializable]
    public class Bilhete : IComparable<Bilhete>
    {
        #region Atributes
        int idBilhete;
        DateTime dataEmissao;
        DateTime dataValidade;
        Visitante visitanteBilhete;
        Espetaculo espetaculoBilhete;
        bool ativo;
        #endregion

        #region Methods

        /// <summary>
        /// Verifica se o bilhete ainda é válido.
        /// </summary>
        /// <returns>
        /// true se ainda estiver valido senao false; 
        /// </returns>
        public bool EstaValido()
        {
            if (ativo && DateTime.Now <= DataValidade == true)
            {
                return true;
            }
            return false;
        }

        public int CompareTo(Bilhete? other)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Constructors
        public Bilhete(int idBilhete, DateTime dataEmissao, DateTime dataValidade, Visitante visitanteBilhete, Espetaculo espetaculoBilhete, bool ativo)
        {
            this.idBilhete = idBilhete;
            this.dataEmissao = dataEmissao;
            this.dataValidade = dataValidade;
            this.visitanteBilhete = visitanteBilhete;
            this.espetaculoBilhete = espetaculoBilhete;
            this.ativo = ativo;
        }
        #endregion

        #region Properties

        public int IDBilhete
        {
            get { return idBilhete; }
            set { idBilhete = value; }

        }

        public DateTime DataEmissao
        {
            get { return dataEmissao; }
            set { dataEmissao = value; }
        }

        public DateTime DataValidade
        {
            get { return dataValidade; }
            set { dataValidade = value; }
        }

        public Visitante VisitanteBilhete
        {
            get { return visitanteBilhete; }
            set { visitanteBilhete = value; }
        }

        public Espetaculo EspetaculoBilhete
        {
            get { return espetaculoBilhete; }
            set { espetaculoBilhete = value; }
        }

        public bool Ativo
        {
            get { return ativo; }
            set { ativo = value; }
        }


        #endregion
    }
}
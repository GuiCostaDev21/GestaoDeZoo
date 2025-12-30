/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Espetaculo.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 16:16:14
 * Updated   : 08/11/2025 16:16:14
 * Version   : 1.0
 * 
 * Description:
 * Representa um evento com animais e funcionários, associado a bilhetes vendidos aos visitantes. 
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

namespace BO
{
    /// <summary>
    /// Espetaculo no zoologico
    /// </summary>
    [Serializable]
    public class Espetaculo : Evento,IComparable<Espetaculo>
    {
        #region Atributes
        float custos;
        float preco;
        float duracao;
        int capacidade;
        #endregion

        #region Methods



        public int CompareTo(Espetaculo? other)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Constructors
        public Espetaculo(float custos, float preco, float duracao, int capacidade, int idEvento, string nomeEvento, DateTime dataEvento, string localEvento) : base(idEvento, nomeEvento, dataEvento, localEvento)
        {
            this.custos = custos;
            this.preco = preco;
            this.duracao = duracao;
            this.capacidade = capacidade;
        }
        #endregion

        #region Properties
        public float Custos
        {
            get { return custos; }
            set { custos = value; }
        }

        public float Preco
        {
            get { return preco; }
            set { preco = value; }
        }
        public float Duracao
        {
            get { return duracao; }
            set { duracao = value; }
        }
        public int Capacidade
        {
            get { return capacidade; }
            set { capacidade = value; }
        }

        #endregion
    }
}

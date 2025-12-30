/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Habitat.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 15:57:55
 * Updated   : 08/11/2025 15:57:55
 * Version   : 1.0
 * 
 * Description:
 * Representa o habitat de um animal, incluindo nome, tipo e os animais que o ocupam. 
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
    /// Habitat dos animais no zoologico
    /// </summary>
    [Serializable]
    public class Habitat
    {
        #region Atributes
        int idJaula;
        TipoAmbiente tipoAmbiente;//tipo de ambiente (aquatico / terrestre , etc)
        string localizacao;
        float temperatura;
        int capacidade;
        Funcionario responsavel;
        #endregion

        #region Methods

        /// <summary>
        /// Verifica se ainda é ha espaco paara adicionar mais animais .
        /// </summary>
        /// <param name="animaisAtuais">Numero atual de animais</param>
        /// <returns>retorna true se houver espaço senao false.</returns>
        public bool HaEspacoDisponivel(int animaisAtuais)
        {
            if (capacidade<=animaisAtuais)
            {
                return true;
            }
            return false;
        }
        #endregion

        #region Constructors
        public Habitat(int idJaula, TipoAmbiente tipoAmbiente, string localizacao, float temperatura, int capacidade, Funcionario responsavel)
        {
            this.idJaula = idJaula;
            this.tipoAmbiente = tipoAmbiente;
            this.localizacao = localizacao;
            this.temperatura = temperatura;
            this.capacidade = capacidade;
            this.responsavel = responsavel;
        }
        #endregion

        #region Properties
        public int IdJaula
        {
            get { return idJaula; }
            set { idJaula = value; }
        }
        public TipoAmbiente TipoAmbiente
        {
            get { return tipoAmbiente; }
            set { tipoAmbiente = value; }
        }
        public string Localizacao
        {
            get { return localizacao; }
            set { localizacao = value; }
        }
        public float Temperatura
        {
            get { return temperatura; }
            set { temperatura = value; }
        }
        public int Capacidade
        {
            get { return capacidade; }
            set { capacidade = value; }
        }

        #endregion
    }
}

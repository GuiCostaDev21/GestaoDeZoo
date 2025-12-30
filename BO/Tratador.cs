/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Tratador.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 16:23:49
 * Updated   : 08/11/2025 16:23:49
 * Version   : 1.0
 * 
 * Description:
 * Subclasse de Funcionario especializada no cuidado dos animais e ajuda em espetáculos. 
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

namespace BO {
    /// <summary>
    /// Subclasse de Funcionario que cuida dos animais.
    /// </summary>
    [Serializable]
    public class Tratador : Funcionario
    {
        #region Atributes

        string setor;
        #endregion

        #region Methods

        /// <summary>
        /// Verifica se o tratador é responsável pelo setor especificado.
        /// </summary>
        /// <param name="verificarSetor">setor a ser verificado.</param>
        /// <returns>Retorna true se o tratador pertence ao setor senao false.</returns>
        public bool PertenceAoSetor(string verificarSetor)
        {
            if (setor==verificarSetor)
            {
                return true;
            }
            return false;
        }
        #endregion

        #region Constructors
        public Tratador(string setor, string nome, int idFuncionario, string cargo, float salario, string turno, int contacto) : base(nome, idFuncionario, cargo, salario, turno, contacto)
        {
            this.setor = setor;
        }
        #endregion

        #region Properties
        public string Setor
        {
            get { return setor; }
            set { setor = value; }
        }
        #endregion
    }
}

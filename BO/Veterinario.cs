/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Veterinario.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 16:22:02
 * Updated   : 08/11/2025 16:22:02
 * Version   : 1.0
 * 
 * Description:
 * Subclasse de Funcionario especializada em assistência veterinária e acompanhamento dos animais. 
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
    /// Subclasse de Funcionario que cuida da saude dos animais.
    /// </summary>
    [Serializable]
    public class Veterinario : Funcionario
    {
        #region Atributes
        string especializacao;
        int anosExperiencia;

        #endregion

        #region Methods

        /// <summary>
        /// Verifica se o veterinário possui a especializacao.
        /// </summary>
        /// <param name="tipoEspecializacao">especialização a ser verificada.</param>
        /// <returns>Retorna true se o veterinário tiver essa especializacao senao false.</returns>
        public bool TemEspecializao(string tipoEspecializacao)
        {
            if (tipoEspecializacao==especializacao)
            {
                return true;
            }
            return false;
        }
        #endregion

        #region Constructors
        public Veterinario(string especializacao, int anosExperiencia, string nome, int idFuncionario, string cargo, float salario, string turno, int contacto) : base(nome, idFuncionario, cargo, salario, turno, contacto)
        {
            this.especializacao = especializacao;
            this.anosExperiencia = anosExperiencia;

        }
        #endregion

        #region Properties
        public string Especializacao
        {
            get { return especializacao; }
            set { especializacao = value; }
        }
        public int AnosExperiencia
        {
            get { return anosExperiencia; }
            set { anosExperiencia = value; }
        }
        #endregion
    }
}

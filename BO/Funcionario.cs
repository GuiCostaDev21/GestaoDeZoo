/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Funcionario.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 16:03:39
 * Updated   : 08/11/2025 16:03:39
 * Version   : 1.0
 * 
 * Description:
 * Classe base para todos os funcionários, com informações como nome, cargo, salário e contacto. 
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
    /// É a base para todos os funcionários
    /// </summary>
    [Serializable]
    public class Funcionario : IComparable<Funcionario>
    {
        #region Atributes
        string nome;
        int idFuncionario;
        string cargo;
        float salario;
        string turno;
        int contacto;
        #endregion

        #region Methods

        /// <summary>
        /// Altera o turnõ do funcionário.
        /// </summary>
        /// <param name="novoTurno">novo turno a ser definido.</param>
        /// <returns>Retorna o turno atualizado.</returns>
        public string AlterarTurno(string novoTurno)
        {
            
            turno = novoTurno;
            return turno;
        }

        /// <summary>
        /// Aplica um aumento salarial ao funcionário e retorna o novo salario.
        /// </summary>
        /// <param name="percentual">Percentagem de aumento.</param>
        /// <returns>Retorna novo salario.</returns>
        public float AumentarSalario(float percentagem)
        {

            return salario;
        }

        public int CompareTo(Funcionario? other)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Constructors
        public Funcionario(string nome, int idFuncionario, string cargo, float salario, string turno, int contacto)
        {
            this.nome = nome;
            this.idFuncionario = idFuncionario;
            this.cargo = cargo;
            this.salario = salario;
            this.turno = turno;
            this.contacto = contacto;
        }
        #endregion

        #region Properties
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public int IdFuncionario
        {
            get { return idFuncionario; }
            set { idFuncionario = value; }
        }

        public string Cargo
        {
            get { return cargo; }
            set { cargo = value; }
        }

        public string Turno
        {
            get { return turno; }
            set { turno = value; }
        }

        public int Contacto
        {
            get { return contacto; }
            set { contacto = value; }
        }
        #endregion
    }
}

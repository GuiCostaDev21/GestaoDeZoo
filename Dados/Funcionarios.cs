/**************************************************************
 * Project   : Dados
 * File      : Funcionarios.cs
 * Author    : Guilherme Costa
 * Created   : 19/12/2025 11:53:21
 * Updated   : 19/12/2025 11:53:21
 * Version   : 1.0
 * 
 * Description:
 * [Descreva brevemente a funcionalidade deste arquivo/classe.]
 * 
 * Notes:
 * - [Coloque aqui]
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

namespace Dados
{
    public class Funcionarios
    {
        #region Atributes
        static Dictionary<int, Funcionario> dictFuncionarios = new Dictionary<int, Funcionario>();
        #endregion

        #region Methods
        public static bool CriarFuncionario(Funcionario func)
        {
            if (func == null)
            {
                return false;
            }
            if (dictFuncionarios.ContainsKey(func.IdFuncionario))
            {
                return false;//ja existe
            }
            dictFuncionarios.Add(func.IdFuncionario, func);
            return true;
        }

        public static Funcionario LerFuncionario(int id)
        {
            if (dictFuncionarios.ContainsKey(id))
            {
                return dictFuncionarios[id];
            }
            return null;
        }

        public static bool AtualizarFuncionario(Funcionario func)
        {
            if (func == null)
            {
                return false;
            }
            dictFuncionarios[func.IdFuncionario] = func;
            return true;
        }

        public static bool RemoverFuncionario(Funcionario func)
        {
            if (func == null)
            {
                return false;
            }
            dictFuncionarios.Remove(func.IdFuncionario);
            return true;
        }
        #endregion


        #region Properties
        #endregion
    }
}

/**************************************************************
 * Project   : Dados
 * File      : EventoBD.cs
 * Author    : Guilherme Costa
 * Created   : 23/12/2025 15:53:44
 * Updated   : 23/12/2025 15:53:44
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
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using BO;

namespace Dados
{
    public class EventoBD
    {
        #region Atributes
        static Dictionary<int, Funcionario> funcionariosEnvolvidos = new Dictionary<int, Funcionario>();// estrutura de dados para funcionarios envolvidos
        static Dictionary<int, Animal> animaisEnvolvidos = new Dictionary<int, Animal>();// estrutura de dados que guarda animais envolvidos

        #endregion

        #region Methods

        public static bool AdicionarFuncionarioEvento(Funcionario func)
        {
            if (func==null)
            {
                return false;
            }
            funcionariosEnvolvidos.Add(func.IdFuncionario,func);
            return true;
        }

        public static bool RemoverFuncionarioEvento(Funcionario func)
        {
            if (func==null)
            {
                return false;
            }
            funcionariosEnvolvidos.Remove(func.IdFuncionario);
            return true;
        }


        public static bool AdicionarAnimalEvento(Animal a)
        {
            if (a == null)
            {
                return false;
            }
            animaisEnvolvidos.Add(a.IdAnimal, a);
            return true;
        }

        public static bool RemoverAnimalEvento(Animal a)
        {
            if (a == null)
            {
                return false;
            }
            funcionariosEnvolvidos.Remove(a.IdAnimal);
            return true;
        }

        #endregion


        #region Properties
        #endregion
    }
}

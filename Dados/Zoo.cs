/**************************************************************
 * Project   : Dados
 * File      : Zoo.cs
 * Author    : Guilherme Costa
 * Created   : 18/12/2025 13:25:38
 * Updated   : 18/12/2025 13:25:38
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
    public class Zoo
    {
        #region Atributes
        string nome;
        string morada;
        string contacto;
        static Dictionary<int, Habitat> habitats = new Dictionary<int, Habitat>();
        static Dictionary<int, Funcionario> funcionarios = new Dictionary<int, Funcionario>();
        static Dictionary<int, Visitante> visitantes = new Dictionary<int, Visitante>();
        static List<Calendario> calendarios = new List<Calendario>();
        #endregion

        #region Methods


        #endregion


        #region Properties
        #endregion
    }
}

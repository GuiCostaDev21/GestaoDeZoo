/**************************************************************
 * Project   : Dados
 * File      : Visitantes.cs
 * Author    : Guilherme Costa
 * Created   : 19/12/2025 11:54:46
 * Updated   : 19/12/2025 11:54:46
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
    public class Visitantes
    {
        #region Atributes
        static Dictionary<int, Visitante> dictVisitantes = new Dictionary<int, Visitante>();
        #endregion

        #region Methods
        public static bool CriarVisitante(Visitante v)
        {
            if (v == null)
            {
                return false;
            }
            if (dictVisitantes.ContainsKey(v.IdVisitante))
            {
                return false;//ja existe
            }
            dictVisitantes.Add(v.IdVisitante, v);
            return true;
        }

        public static Visitante LerVisitante(int id)
        {
            if (dictVisitantes.ContainsKey(id))
            {
                return dictVisitantes[id];
            }
            return null;
        }

        public static bool AtualizarVisitantes(Visitante v)
        {
            if (v == null)
            {
                return false;
            }
            dictVisitantes[v.IdVisitante] = v;
            return true;
        }

        public static bool RemoverVisitantes(Visitante v)
        {
            if (v == null)
            {
                return false;
            }
            dictVisitantes.Remove(v.IdVisitante);
            return true;
        }
        #endregion


        #region Properties
        #endregion
    }
}

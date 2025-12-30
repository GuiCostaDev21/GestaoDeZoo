/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Calendario.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 16:09:14
 * Updated   : 08/11/2025 16:09:14
 * Version   : 1.0
 * 
 * Description:
 * Representa o calendário de atividades do zoológico, incluindo tarefas e eventos. 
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
    /// Calendario de atividades do zoologico
    /// </summary>
    public class Calendario
    {
        #region Atributes
        int idCalendario;
        static List<Evento> calendarioDeEventos = new List<Evento>();//estrutura de dados que guarda eventos;
        #endregion

        #region Methods

        /// <summary>
        /// Adiciona um evento ao calendário.
        /// </summary>
        /// <param name="evento">Descrição do evento a ser adicionado.</param>
        /// <returns>Retorna true se o evento for adicionado com sucesso senao false.</returns>
        public static bool AdicionarEvento(Evento e)
        {
            if (e == null)
            {
                return false;
            }
            calendarioDeEventos.Add(e);
            return true;
        }

        /// <summary>
        /// Remove um evento do calendário.
        /// </summary>
        /// <param name="evento">Descrição do evento a ser removido.</param>
        /// <returns>Retorna true se o evento for removido com sucesso</returns>
        public static bool RemoverEvento(Evento e)
        {
            if (e == null)
            {
                return false;
            }
            calendarioDeEventos.Remove(e);
            return true;
        }

        public static List<Evento> ObterTodosEventos()
        {
            return new List<Evento>(calendarioDeEventos);
        }
        #endregion


        #region Properties
        public int IDCalendario
        {
            get { return idCalendario; }
            set { idCalendario = value; }
        }


        #endregion
    }
}

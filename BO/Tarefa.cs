/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Tarefa.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 16:18:02
 * Updated   : 08/11/2025 16:18:02
 * Version   : 1.0
 * 
 * Description:
 * Representa uma tarefa do zoológico, como limpeza de jaulas ou manutenção, associada a funcionários e datas. 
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
    /// Tarefa no zoologico , como limpeza e manutencao
    /// </summary>
    [Serializable]
    public class Tarefa : Evento
    {
        #region Atributes
        string tipoTarefa;
        #endregion

        #region Methods


        #endregion

        #region Constructors
        public Tarefa(string tipotarefa, int idEvento, string nomeEvento, DateTime dataEvento, string localEvento) : base(idEvento, nomeEvento, dataEvento, localEvento)
        {
            tipoTarefa = tipotarefa;
        }
        #endregion

        #region Properties
        public string TipoTarefa
        {
            get { return tipoTarefa; }
            set { tipoTarefa = value; }
        }
        #endregion
    }
}

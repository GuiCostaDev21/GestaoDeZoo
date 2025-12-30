/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Evento.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 16:10:03
 * Updated   : 08/11/2025 16:10:03
 * Version   : 1.0
 * 
 * Description:
 * Representa um evento geral do zoológico, como atividades, palestras e pode incluir vários participantes. 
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
    /// Eventos gerais do zoologico
    /// </summary>
    [Serializable]
    public class Evento : IComparable<Evento>
    {
        #region Atributes
        int idEvento;
        string nome;
        DateTime data;
        string local;

        #endregion

        #region Methods
        #endregion



        public int CompareTo(Evento? other)
        {
            throw new NotImplementedException();
        }

        #region Constructors
        public Evento(int idEvento, string nomeEvento, DateTime dataEvento, string localEvento)
        {
            this.idEvento = idEvento;
            nome = nomeEvento;
            data = dataEvento;
            local = localEvento;
        }
        #endregion

        #region Properties

        public int IdEvento
        {
            get { return idEvento; }
            set { idEvento = value; }
        }
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public DateTime Data
        {
            get { return data; }
            set { data = value; }
        }

        public string Local
        {
            get { return local; }
            set { local = value; }
        }
        #endregion
    }
}

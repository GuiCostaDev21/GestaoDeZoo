/**************************************************************
 * Project   : Dados
 * File      : VeterinarioBD.cs
 * Author    : Guilherme Costa
 * Created   : 23/12/2025 16:02:01
 * Updated   : 23/12/2025 16:02:01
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
    public class VeterinarioBD
    {
        #region Atributes
        static Dictionary<int, Animal> animaisResponsavel = new Dictionary<int, Animal>();//estrutura de animais que é responsavel
        static List<Tarefa> tarefasRealizadas = new List<Tarefa>();//estrtura que guarda as tarefas realizadas
        #endregion

        #region Methods
        public static bool ResponsabilizarPorAnimal(Animal a)
        {
            if (a == null)
            {
                return false;
            }
            animaisResponsavel.Add(a.IdAnimal, a);
            return true;
        }

        public static bool RemoverResponsabilidadeAnimal(Animal a)
        {
            if (a == null)
            {
                return false;
            }
            animaisResponsavel.Remove(a.IdAnimal);
            return true;
        }

        public static bool AdicionarTarefaRealizada(Tarefa t)
        {
            if (t == null)
            {
                return false;
            }
            tarefasRealizadas.Add(t);
            return true;
        }

        public static bool RemoverTarefaRealizada(Tarefa t)
        {
            if (t == null)
            {
                return false;
            }
            tarefasRealizadas.Remove(t);
            return true;
        }
        #endregion


        #region Properties
        #endregion
    }
}

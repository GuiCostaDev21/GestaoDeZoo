/**************************************************************
 * Project   : Gestao_de_um_ZOO___Projeto_POO
 * File      : Habitat.cs
 * Author    : Guilherme Costa
 * Created   : 08/11/2025 15:57:55
 * Updated   : 08/11/2025 15:57:55
 * Version   : 1.0
 * 
 * Description:
 * Representa o habitat de um animal, incluindo nome, tipo e os animais que o ocupam. 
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
using Enums;
using BO;

namespace Dados
{
    /// <summary>
    /// Habitat dos animais no zoologico
    /// </summary>
    public class HabitatBD
    {
        #region Atributes
        static Dictionary<int, Animal> habitatdeanimais = new Dictionary<int, Animal>();//estrutura que tem os animais que estão no habitat

        #endregion

        #region Methods

        public static bool AdicionarAnimalHabitat(Animal a) 
        {
            if (a==null)
            {
                return false;
            }
            habitatdeanimais.Add(a.IdAnimal,a);
            return true;
        }
        public static bool RemoverAnimalHabitat(Animal a) 
        {
            if (a == null)
            {
                return false;
            }
            habitatdeanimais.Remove(a.IdAnimal);
            return true;
        }

        public static bool EstaNoHabitat(int id)
        {
            if (id==null)
            {
                return false;
            }

            return habitatdeanimais.ContainsKey(id);
        }

        #endregion


        #region Properties
        public int IdJaula
        {
            get { return idJaula; }
            set { idJaula = value; }
        }
        public TipoAmbiente TipoAmbiente
        {
            get { return tipoAmbiente; }
            set { tipoAmbiente = value; }
        }
        public string Localizacao
        {
            get { return localizacao; }
            set { localizacao = value; }
        }
        public float Temperatura
        {
            get { return temperatura; }
            set { temperatura = value; }
        }
        public int Capacidade
        {
            get { return capacidade; }
            set { capacidade = value; }
        }

        #endregion
    }
}

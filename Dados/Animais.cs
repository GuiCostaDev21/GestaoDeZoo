/**************************************************************
 * Project   : Dados
 * File      : AnimalBD.cs
 * Author    : Guilherme Costa
 * Created   : 19/12/2025 11:46:55
 * Updated   : 19/12/2025 11:46:55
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
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using BO;
using System.IO;

namespace Dados
{
    public class Animais
    {
        #region Atributes
        static Dictionary<int, Animal> dictAnimais = new Dictionary<int, Animal>();// estrutura que guarda animais
        #endregion

        #region Methods
        public static bool CriarAnimal(Animal a) 
        {
            if (a==null)
            {
                return false;
            }
            if (dictAnimais.ContainsKey(a.IdAnimal))
            {
                return false;//ja existe
            }
            dictAnimais.Add(a.IdAnimal, a);
            return true;
        }

        public static Animal LerAnimal(int id)
        {
            if (dictAnimais.ContainsKey(id))
            {
                return dictAnimais[id];
            }
            return null;
        }

        public static bool AtualizarAnimal(Animal a)
        {
            if (a==null)
            {
                return false;
            }
            dictAnimais[a.IdAnimal] = a;
            return true;
        }

        public static bool RemoverAnimal(Animal a)
        {
            if (a==null)
            {
                return false;
            }
            dictAnimais.Remove(a.IdAnimal);
            return true;
        }

        public static Animal ObterAnimal(int id)
        {
            dictAnimais.TryGetValue(id, out Animal animal);//null se nao existir
            return animal;
        }




        public static bool GuardarAnimaisFicheiro(string caminho)
        {
            try
            {
                using (FileStream fs = new FileStream(caminho, FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(fs, dictAnimais);
                }
                return true;
            }
            catch(Exception exc)
            {
                throw new IOException("Erro ao guardar ficheiro de animais.", exc);
            }
        }

        public static bool CarregarAnimaisFicheiro(string caminho)
        {
            try
            {
                using (FileStream fs = new FileStream(caminho, FileMode.Open))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    dictAnimais = (Dictionary<int, Animal>)bf.Deserialize(fs);
                    return true;
                }
            }
            catch(Exception exc)
            {
                throw new IOException("Erro ao carregar ficheiro. ",exc);
            }
        }

        #endregion


        #region Properties
        #endregion
    }
}

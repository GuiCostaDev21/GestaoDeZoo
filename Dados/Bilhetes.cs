/**************************************************************
 * Project   : Dados
 * File      : Bilhetes.cs
 * Author    : Guilherme Costa
 * Created   : 19/12/2025 11:55:40
 * Updated   : 19/12/2025 11:55:40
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
using BO;

namespace Dados
{
    public class Bilhetes
    {
        #region Atributes
        static Dictionary<int, Bilhete> dictBilhetes = new Dictionary<int, Bilhete>();
        #endregion

        #region Methods
        public static bool CriarBilhete(Bilhete b)
        {
            if (b == null)
            {
                return false;
            }
            if (dictBilhetes.ContainsKey(b.IDBilhete))
            {
                return false;//ja existe
            }
            dictBilhetes.Add(b.IDBilhete, b);
            return true;
        }

        public static Bilhete LerBilhete(int id)
        {
            if (dictBilhetes.ContainsKey(id))
            {
                return dictBilhetes[id];
            }
            return null;
        }

        public static bool AtualizarBilhetes(Bilhete b)
        {
            if (b == null)
            {
                return false;
            }
            dictBilhetes[b.IDBilhete] = b;
            return true;
        }

        public static bool RemoverBilhete(Bilhete b)
        {
            if (b == null)
            {
                return false;
            }
            dictBilhetes.Remove(b.IDBilhete);
            return true;
        }
        #endregion



        #region Properties
        #endregion
    }
}

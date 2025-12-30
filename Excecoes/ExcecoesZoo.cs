/**************************************************************
 * Project   : Gestao de um ZOO - Projeto POO
 * File      : Excecoes.cs
 * Author    : Guilherme Costa
 * Created   : 05-11-2025
 * Version   : 1.0.0
 * Target    : .NET 8
 * 
 * Description:
 *   Ponto de entrada da aplicação Gestao de um ZOO - Projeto POO.
 **************************************************************/

using System;
using Regras;
using BO;
using Dados;

namespace Gestao_de_um_ZOO___Projeto_POO
{
    public class ExcecoesZoo
    {
        /// <summary>
        /// Exceção base do sistema do Zoológico
        /// </summary>
        public class ZooException : Exception
        {
            public ZooException()
                : base("Ocorreu um erro no sistema do zoo.")
            {
            }
        }
    }
}

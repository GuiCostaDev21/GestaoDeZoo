using System;
using BO;
using Dados;
using System.Collections.Generic;

namespace Regras
{
    public static class ControlaZoo
    {

        public static bool TentarCriarAnimal(Animal a)
        {

            if (a.IdAnimal <= 0)
                return false; //id invalido

            //ja existe
            if (Animais.ObterAnimal(a.IdAnimal) != null)
                return false;

            return Animais.CriarAnimal(a);
        }

        public static bool TentarAtualizarAnimal(Animal a)
        {

            //nao atualiza se nao existir
            if (Animais.ObterAnimal(a.IdAnimal) == null)
                return false;

            return Animais.AtualizarAnimal(a);
        }

        public static bool TentarRemoverAnimal(int id)
        {
            Animal a = Animais.ObterAnimal(id);
            if (a == null)
                return false;

            return Animais.RemoverAnimal(a);
        }

        public static Animal TentarObterAnimal(int id)
        {
            if (id <= 0)
                return null;

            return Animais.ObterAnimal(id);
        }

        public static bool TentarGuardarAnimais(string caminho)
        {
            if (string.IsNullOrWhiteSpace(caminho))
                return false;

            return Animais.GuardarAnimaisFicheiro(caminho);
        }

        public static bool TentarCarregarAnimais(string caminho)
        {
            if (string.IsNullOrWhiteSpace(caminho))
                return false;

            return Animais.CarregarAnimaisFicheiro(caminho);
        }
    }
    public class RegrasCalendario
    {
        public static bool TentarAdicionarEvento(Evento e)
        {
            //nao adicionar dois eventos com o mesmo id
            foreach (var eventoExistente in Calendario.ObterTodosEventos())
            {
                if (eventoExistente.IdEvento == e.IdEvento)
                    return false;
            }
            return Calendario.AdicionarEvento(e);
        }

        public static bool TentarRemoverEvento(Evento e)
        {
            //nao remover eventos que ja ocorreram
            if (e.Data < DateTime.Now)
                return false;

            return Calendario.RemoverEvento(e);
        }
    }
}

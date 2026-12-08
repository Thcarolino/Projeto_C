using System;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe06;

namespace PetShop.Resolucoes.Exe08
{
    public class CoordenadorServicos
    {
        private List<Servico> servicos;

        // Evento baseado no delegate Action<T>
        public event Action<Servico>? NotificarIndisponibilidade;

        public CoordenadorServicos(List<Servico> servicos)
        {
            this.servicos = servicos;
        }

        public void VerificarServicos()
        {
            foreach (Servico servico in servicos)
            {
                Console.WriteLine("\n===== SERVIÇO =====");

                Console.WriteLine(servico);

                bool disponivel = servico.PodeAgendar();

                Console.WriteLine(
                    servico.DescreverDisponibilidade());

                Console.WriteLine(
                    $"Pode agendar? {disponivel}");

                if (!disponivel)
                {
                    NotificarIndisponibilidade?.Invoke(servico);
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe06;

namespace PetShop.Resolucoes.Exe11
{
    public class FiltroServicos
    {
        public static void FiltrarEExibir(
            List<Servico> servicos, string categoria)
        {
            // Lambda responsável por filtrar os serviços
            Func<Servico, bool> filtro = servico =>
                string.Equals(
                    servico.Categoria,
                    categoria,
                    StringComparison.OrdinalIgnoreCase);

            // Lambda responsável por exibir o resumo
            Action<Servico> exibirResumo = servico =>
                Console.WriteLine(
                    $"Nome: {servico.Nome} | " +
                    $"Ano: {servico.AnoCriacao} | " +
                    $"Código: {servico.CodigoServico}");

            List<Servico> servicosFiltrados =
                new List<Servico>();

            foreach (Servico servico in servicos)
            {
                if (filtro(servico))
                {
                    servicosFiltrados.Add(servico);
                }
            }

            // Lambda responsável pela ordenação
            servicosFiltrados.Sort((a, b) =>
                a.AnoCriacao.CompareTo(b.AnoCriacao));

            Console.WriteLine(
                $"\n===== SERVIÇOS DE {categoria.ToUpper()} =====");

            if (servicosFiltrados.Count == 0)
            {
                Console.WriteLine(
                    "Nenhum serviço encontrado nessa categoria.");

                return;
            }

            foreach (Servico servico in servicosFiltrados)
            {
                exibirResumo(servico);
            }

            Console.WriteLine(
                $"\nTotal encontrado: {servicosFiltrados.Count}");
        }
    }
}

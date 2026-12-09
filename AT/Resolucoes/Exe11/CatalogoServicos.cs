using System;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe06;

namespace PetShop.Resolucoes.Exe11
{
    public class CatalogoServicos
    {
        public static Dictionary<string, List<Servico>>
            AgruparPorCategoria(List<Servico> servicos)
        {
            Dictionary<string, List<Servico>> grupos =
                new Dictionary<string, List<Servico>>();

            foreach (Servico servico in servicos)
            {
                if (!grupos.ContainsKey(servico.Categoria))
                {
                    grupos[servico.Categoria] =
                        new List<Servico>();
                }

                grupos[servico.Categoria].Add(servico);
            }

            return grupos;
        }

        public static void ExibirCategorias(
            Dictionary<string, List<Servico>> grupos)
        {
            string categoriaMaior = "";
            int maiorQuantidade = 0;

            Console.WriteLine("===== SERVIÇOS POR CATEGORIA =====");

            foreach (var grupo in grupos)
            {
                Console.WriteLine(
                    $"{grupo.Key}: {grupo.Value.Count} serviços");

                if (grupo.Value.Count > maiorQuantidade)
                {
                    maiorQuantidade = grupo.Value.Count;
                    categoriaMaior = grupo.Key;
                }
            }

            if (grupos.Count == 0)
            {
                Console.WriteLine("Nenhum serviço cadastrado.");
                return;
            }

            Console.WriteLine(
                $"\nCategoria com mais serviços: {categoriaMaior}");

            Console.WriteLine(
                $"Quantidade: {maiorQuantidade}");
        }
    }
}

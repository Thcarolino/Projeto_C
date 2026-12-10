using System;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe07;

namespace PetShop.Resolucoes.Exe10
{
    public class MapaEstacoes
    {
        private string?[,] estacoes;

        public MapaEstacoes()
        {
            // 3 corredores e 4 posições
            estacoes = new string?[3, 4];

            // Preenchendo algumas posições
            estacoes[0, 0] = "1234567890123";
            estacoes[0, 2] = "1234567890124";
            estacoes[1, 1] = "1234567890125";
            estacoes[2, 0] = "1234567890126";
            estacoes[2, 3] = "1234567890127";
        }

        public void ExibirMapa()
        {
            Console.WriteLine("===== MAPA DE ESTAÇÕES =====");

            for (int i = 0; i < estacoes.GetLength(0); i++)
            {
                char corredor = (char)('A' + i);

                Console.WriteLine($"\nCorredor {corredor}:");

                for (int j = 0; j < estacoes.GetLength(1); j++)
                {
                    string codigo = estacoes[i, j] ?? "Vazio";

                    Console.WriteLine(
                        $"Posição {j + 1:D2}: {codigo}");
                }
            }
        }

        public (int Corredor, int Posicao)? BuscarServico(
            string codigoServico)
        {
            for (int i = 0; i < estacoes.GetLength(0); i++)
            {
                for (int j = 0; j < estacoes.GetLength(1); j++)
                {
                    if (estacoes[i, j] == codigoServico)
                    {
                        return (i, j);
                    }
                }
            }

            return null;
        }

// Método para exibir o mapa integrado de estações com base na lista de serviços e utilizado no sistema de pet shop.
public static void ExibirMapaIntegrado(
    List<Servico> servicos)
{
    string?[,] mapa = new string?[3, 4];

    foreach (Servico servico in servicos)
    {
        if (servico is ServicoEstetica estetica
            && estetica.EstacaoOcupada)
        {
            string estacao = estetica.EstacaoAtendimento
                .Trim()
                .ToUpperInvariant();

            string[] partes = estacao.Split('-');

            if (partes.Length != 2)
            {
                continue;
            }

            string corredorTexto = partes[0].Trim();
            string posicaoTexto = partes[1].Trim();

            if (corredorTexto.Length != 1
                || !int.TryParse(
                    posicaoTexto, out int posicao))
            {
                continue;
            }

            int corredor = corredorTexto[0] - 'A';

            if (corredor >= 0
                && corredor < mapa.GetLength(0)
                && posicao >= 1
                && posicao <= mapa.GetLength(1))
            {
                mapa[corredor, posicao - 1] =
                    estetica.CodigoServico;
            }
        }
    }

    Console.WriteLine("\n===== MAPA DE ESTAÇÕES =====");

    for (int i = 0; i < mapa.GetLength(0); i++)
    {
        for (int j = 0; j < mapa.GetLength(1); j++)
        {
            char corredor = (char)('A' + i);

           string estado = mapa[i, j] == null
              ? "Livre" 
              : $"Ocupado - Serviço: {mapa[i, j]}";

            Console.WriteLine(
                $"{corredor}-{j + 1:D2}: {estado}");
        }
    }
}
    }
}

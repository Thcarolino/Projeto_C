using System;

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
    }
}

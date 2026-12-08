using System;
using PetShop.Resolucoes.Exe09;

namespace PetShop.Resolucoes.Exe10
{
    public class TesteMapaEstacoes
    {
        public static void Executar()
        {
            MapaEstacoes mapa = new MapaEstacoes();

            mapa.ExibirMapa();

            Console.WriteLine("\n===== BUSCA DE SERVIÇOS =====");
            Console.WriteLine("Digite uma linha vazia para sair.");

            while (true)
            {
                Console.Write("\nInforme o código do serviço: ");

                string? entrada = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(entrada))
                {
                    break;
                }

                if (!ValidadorCodigoServico.TryValidarCodigo(
                    entrada, out string codigoValido))
                {
                    Console.WriteLine("Código inválido!");
                    continue;
                }

                var resultado = mapa.BuscarServico(codigoValido);

                if (resultado.HasValue)
                {
                    char corredor =
                        (char)('A' + resultado.Value.Corredor);

                    int posicao = resultado.Value.Posicao + 1;

                    Console.WriteLine("Serviço encontrado!");

                    Console.WriteLine($"Corredor: {corredor}");
                    Console.WriteLine($"Posição: {posicao:D2}");
                }
                else
                {
                    Console.WriteLine("Serviço não encontrado.");
                }
            }

            Console.WriteLine("\nBusca encerrada.");
        }
    }
}

using System;

namespace PetShop.Resolucoes.Exe04
{
    public class LeituraServicos
    {
        public static void Executar()
        {
            Console.WriteLine("===== CADASTRO DE SERVIÇOS =====");
            Console.WriteLine("Formato: Nome;Categoria;AnoCriacao;CodigoServico");
            Console.WriteLine("Digite uma linha vazia para encerrar.");

            while (true)
            {
                Console.Write("\nInforme os dados do serviço: ");
                string? linha = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(linha))
                {
                    break;
                }

                string[] partes = linha.Split(';');

                if (partes.Length < 4 || partes.Length > 4)
                {
                    Console.WriteLine("Erro: o serviço não possui exatamente quatro campos.");
                    continue;
                }

                string nome = partes[0];
                string categoria = partes[1];
                string anoCriacao = partes[2];
                string codigoServico = partes[3];

                Console.WriteLine("\n===== RESUMO DO SERVIÇO =====");
                Console.WriteLine($"Nome: {nome}");
                Console.WriteLine($"Categoria: {categoria}");
                Console.WriteLine($"Ano de criação: {anoCriacao}");
                Console.WriteLine($"Código do serviço: {codigoServico}");
            }

            Console.WriteLine("\nSistema encerrado.");
        }
    }
}

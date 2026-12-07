using System;

namespace PetShop.Resolucoes.Exe05
{
    public class LeituraServicosRefatorada
    {
        public static (string Nome, string Categoria,
            string AnoCriacao, string CodigoServico)
            ParsearLinha(string linha)
        {
            string[] partes = linha.Split(';');

            if (partes.Length != 4)
            {
                throw new ArgumentException(
                    "O serviço não possui exatamente quatro campos.");
            }

            return (partes[0], partes[1], partes[2], partes[3]);
        }

        public static string FormatarResumo(
            string nome, string categoria,
            string anoCriacao, string codigoServico)
        {
            return FormatarResumo(
                nome, categoria, anoCriacao, codigoServico, true);
        }

        public static string FormatarResumo(
            string nome, string categoria,
            string anoCriacao, string codigoServico,
            bool incluirCodigo)
        {
            string resumo = $"Nome: {nome}\n" +
                            $"Categoria: {categoria}\n" +
                            $"Ano de criação: {anoCriacao}";

            if (incluirCodigo)
            {
                resumo += $"\nCódigo do serviço: {codigoServico}";
            }

            return resumo;
        }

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

                try
                {
                    var dados = ParsearLinha(linha);

                    Console.WriteLine("\n===== RESUMO COMPLETO =====");

                    Console.WriteLine(FormatarResumo(
                        dados.Nome,
                        dados.Categoria,
                        dados.AnoCriacao,
                        dados.CodigoServico));

                    Console.WriteLine("\n===== RESUMO SEM CÓDIGO =====");

                    Console.WriteLine(FormatarResumo(
                        dados.Nome,
                        dados.Categoria,
                        dados.AnoCriacao,
                        dados.CodigoServico,
                        false));
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }

            Console.WriteLine("\nSistema encerrado.");
        }
    }
}


using System;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe07;
using PetShop.Resolucoes.Exe09;

namespace PetShop.Resolucoes.Exe13
{
    public class CadastroServicos
    {
        public static void Cadastrar(List<Servico> servicos)
        {
            Console.WriteLine("\n===== CADASTRO DE SERVIÇO =====");

            Console.WriteLine("1 - Estética");
            Console.WriteLine("2 - Hospedagem");

            Console.Write("Informe o tipo de serviço: ");
            string? tipo = Console.ReadLine();

            if (tipo != "1" && tipo != "2")
            {
                Console.WriteLine("Tipo de serviço inválido!");
                return;
            }

            Console.Write("Nome do serviço: ");
            string? nome = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("O nome não pode ser vazio.");
                return;
            }

            string categoria = tipo == "1"
                ? "Estética"
                : "Hospedagem";

            Console.Write("Ano de criação: ");

            if (!int.TryParse(Console.ReadLine(), out int ano)
                || ano <= 0
                || ano > DateTime.Now.Year)
            {
                Console.WriteLine("Ano de criação inválido!");
                return;
            }

            Console.Write("Código do serviço: ");

            if (!ValidadorCodigoServico.TryValidarCodigo(
                Console.ReadLine(), out string codigo))
            {
                Console.WriteLine("Código inválido!");
                return;
            }

            // Verifica se o código já está cadastrado
            foreach (Servico existente in servicos)
            {
                if (existente.CodigoServico == codigo)
                {
                    Console.WriteLine("Código já cadastrado!");
                    return;
                }
            }

            Servico novoServico;

            if (tipo == "1")
            {
                Console.Write("Estação de atendimento (A-01 até C-04):  ");
                string? estacao = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(estacao))
                {
                    Console.WriteLine("Estação inválida!");
                    return;
                }


estacao = estacao.Trim().ToUpperInvariant();

if (estacao.Length != 4
    || estacao[0] < 'A'
    || estacao[0] > 'C'
    || estacao[1] != '-'
    || estacao[2] != '0'
    || estacao[3] < '1'
    || estacao[3] > '4')
{
    Console.WriteLine(
        "Estação inválida! Utilize o formato A-01 até C-04.");

    return;
}

                novoServico = new ServicoEstetica(
                    nome.Trim(),
                    categoria,
                    ano,
                    codigo,
                    estacao.Trim());
            }
            else
            {
                Console.Write("Data prevista de saída (dd/MM/yyyy): ");

                if (!DateTime.TryParseExact(
                    Console.ReadLine(),
                    "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime dataSaida))
                {
                    Console.WriteLine("Data inválida!");
                    return;
                }

                if (dataSaida.Date < DateTime.Today)
                {
                    Console.WriteLine(
                        "A data de saída não pode estar no passado.");

                    return;
                }

                // Considera o prazo até o final do dia informado
                dataSaida = dataSaida.Date.AddDays(1).AddTicks(-1);

                novoServico = new ServicoHospedagem(
                    nome.Trim(),
                    categoria,
                    ano,
                    codigo,
                    dataSaida);
            }

            servicos.Add(novoServico);

            Console.WriteLine("\nServiço cadastrado com sucesso!");
            Console.WriteLine(novoServico);
        }
    }
}

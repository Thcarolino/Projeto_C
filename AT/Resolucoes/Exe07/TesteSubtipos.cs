using System;
using PetShop.Resolucoes.Exe06;

namespace PetShop.Resolucoes.Exe07
{
    public class TesteSubtipos
    {
        // O is é mais legível quando queremos verificar
        // e converter o tipo em uma única expressão.
        public static void ExibirEstacaoComIs(Servico servico)
        {
            if (servico is ServicoEstetica estetica)
            {
                Console.WriteLine(
                    $"Estação: {estetica.EstacaoAtendimento}");
            }
            else
            {
                Console.WriteLine("O serviço não é de estética.");
            }
        }

        // O as é mais legível quando queremos armazenar
        // o resultado da conversão antes de verificar o null.
        public static void ExibirEstacaoComAs(Servico servico)
        {
            ServicoEstetica? estetica = servico as ServicoEstetica;

            if (estetica != null)
            {
                Console.WriteLine(
                    $"Estação: {estetica.EstacaoAtendimento}");
            }
            else
            {
                Console.WriteLine("O serviço não é de estética.");
            }
        }

        public static void Executar()
        {
            ServicoEstetica estetica = new ServicoEstetica(
                "Banho e Tosa",
                "Estética",
                2024,
                "16251Cd",
                "Estação 01");

            ServicoHospedagem hospedagem = new ServicoHospedagem(
                "Hospedagem Diária",
                "Hospedagem",
                2025,
                "726711ED",
                DateTime.Now.AddDays(3));

            Console.WriteLine("===== SERVIÇO DE ESTÉTICA =====");
            Console.WriteLine(estetica);
            Console.WriteLine(estetica.DescreverDisponibilidade());
            Console.WriteLine($"Pode agendar? {estetica.PodeAgendar()}");

            Console.WriteLine("\n===== SERVIÇO DE HOSPEDAGEM =====");
            Console.WriteLine(hospedagem);
            Console.WriteLine(hospedagem.DescreverDisponibilidade());
            Console.WriteLine($"Pode agendar? {hospedagem.PodeAgendar()}");

            Console.WriteLine("\n===== TESTE DE ESTAÇÃO OCUPADA =====");
            estetica.EstacaoOcupada = true;
            Console.WriteLine(estetica.DescreverDisponibilidade());
            Console.WriteLine($"Pode agendar? {estetica.PodeAgendar()}");

            Console.WriteLine("\n===== TESTE DE CAPACIDADE =====");
            hospedagem.CapacidadeAtingida = true;
            Console.WriteLine(hospedagem.DescreverDisponibilidade());
            Console.WriteLine($"Pode agendar? {hospedagem.PodeAgendar()}");

            Console.WriteLine("\n===== TESTE DE PRAZO EXPIRADO =====");
            hospedagem.CapacidadeAtingida = false;
            hospedagem.DataPrevistaSaida = DateTime.Now.AddDays(-1);
            Console.WriteLine(hospedagem.DescreverDisponibilidade());
            Console.WriteLine($"Pode agendar? {hospedagem.PodeAgendar()}");

            Console.WriteLine("\n===== TESTE COM IS =====");
            ExibirEstacaoComIs(estetica);
            ExibirEstacaoComIs(hospedagem);

            Console.WriteLine("\n===== TESTE COM AS =====");
            ExibirEstacaoComAs(estetica);
            ExibirEstacaoComAs(hospedagem);
        }
    }
}

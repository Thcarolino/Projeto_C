using System;
using PetShop.Resolucoes.Exe07;

namespace PetShop.Resolucoes.Exe09
{
    public class TesteTratamentoErros
    {
        public static void Executar()
        {
            ServicoEstetica estetica = new ServicoEstetica(
                "Banho e Tosa",
                "Estética",
                2024,
                "1234567890123",
                "Corredor A - Posição 01");

            Console.WriteLine("===== TESTE DE AGENDAMENTO =====");

            for (int tentativa = 1; tentativa <= 2; tentativa++)
            {
                Console.WriteLine($"\nTentativa {tentativa}:");

                try
                {
                    GerenciadorAgendamentos.Agendar(estetica);

                    Console.WriteLine(
                        "Agendamento realizado com sucesso!");
                }
                catch (AtendimentoJaAgendadoException ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine(
                        "Tentativa de agendamento finalizada.");
                }
            }

            Console.WriteLine("\n===== TESTE DE HOSPEDAGEM =====");

            ServicoHospedagem hospedagem =
                new ServicoHospedagem(
                    "Hospedagem Diária",
                    "Hospedagem",
                    2025,
                    "9876543210123",
                    DateTime.Now.AddDays(3));

            hospedagem.CapacidadeAtingida = true;

            try
            {
                GerenciadorAgendamentos.Agendar(hospedagem);

                Console.WriteLine(
                    "Hospedagem agendada com sucesso!");
            }
            catch (AtendimentoJaAgendadoException ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
            finally
            {
                Console.WriteLine(
                    "Tentativa de hospedagem finalizada.");
            }

            Console.WriteLine("\n===== VALIDAÇÃO DE CÓDIGOS =====");
            Console.WriteLine("Digite uma linha vazia para sair.");

            while (true)
            {
                Console.Write("\nInforme o código do serviço: ");
                string? entrada = Console.ReadLine();

                if (string.IsNullOrEmpty(entrada))
                {
                    break;
                }

                if (ValidadorCodigoServico.TryValidarCodigo(
                    entrada, out string codigoValido))
                {
                    Console.WriteLine(
                        $"Código válido: {codigoValido}");
                }
                else
                {
                    Console.WriteLine(
                        "Código inválido! Informe 13 dígitos numéricos.");
                }
            }

            Console.WriteLine("\nSistema encerrado normalmente.");
        }
    }
}

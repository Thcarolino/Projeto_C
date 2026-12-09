using System;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe07;
using PetShop.Resolucoes.Exe09;
using PetShop.Resolucoes.Exe11;

namespace PetShop.Resolucoes.Exe12
{
    public class TesteRefatoracao
    {
        public static void Executar()
        {
            List<Servico> servicos = new List<Servico>
            {
                new ServicoEstetica(
                    "Banho e Tosa",
                    "Estética",
                    2024,
                    "1234567890123",
                    "Corredor A - Posição 01"),

                new ServicoHospedagem(
                    "Hospedagem Diária",
                    "Hospedagem",
                    2025,
                    "9876543210123",
                    DateTime.Now.AddDays(3))
            };

            Console.WriteLine(
                "===== TESTE DA REFATORAÇÃO =====");

            foreach (Servico servico in servicos)
            {
                Console.WriteLine($"\nServiço: {servico.Nome}");

                Console.WriteLine(
                    $"Antes: {servico.DescreverDisponibilidade()}");

                TentarAgendar(servico);

                Console.WriteLine(
                    $"Depois: {servico.DescreverDisponibilidade()}");

                Console.WriteLine(
                    "\nTentando agendar novamente...");

                TentarAgendar(servico);

                ResultadoDisponibilidade? resultado =
                    ConsultaDisponibilidade.BuscarPorCodigo(
                        servicos, servico.CodigoServico);

                Console.WriteLine(
                    ConsultaDisponibilidade.FormatarResultado(
                        resultado));

                Console.WriteLine("------------------------------");
            }

            Console.WriteLine("\nTeste da refatoração encerrado.");
        }

        private static void TentarAgendar(Servico servico)
        {
            try
            {
                GerenciadorAgendamentos.Agendar(servico);

                Console.WriteLine(
                    "Agendamento realizado com sucesso!");
            }
            catch (AtendimentoJaAgendadoException ex)
            {
                Console.WriteLine($"Aviso: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }
}

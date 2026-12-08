using System;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe07;

namespace PetShop.Resolucoes.Exe08
{
    public class TestePolimorfismo
    {
        // Handler responsável por receber a notificação
        public static void ExibirAviso(Servico servico)
        {
            Console.WriteLine(
                $"AVISO: Serviço {servico.CodigoServico} indisponível!");
        }

        public static void Executar()
        {
            ServicoEstetica estetica1 = new ServicoEstetica(
                "Banho e Tosa",
                "Estética",
                2024,
                "ADC73624",
                "Corredor A - Posição 01");

            ServicoEstetica estetica2 = new ServicoEstetica(
                "Banho Simples",
                "Estética",
                2024,
                "DFG98624",
                "Corredor A - Posição 02");

            ServicoHospedagem hospedagem1 =
                new ServicoHospedagem(
                    "Hospedagem Diária",
                    "Hospedagem",
                    2025,
                    "GTD873623",
                    DateTime.Now.AddDays(3));

            ServicoHospedagem hospedagem2 =
                new ServicoHospedagem(
                    "Hospedagem Premium",
                    "Hospedagem",
                    2025,
                    "YHG83923",
                    DateTime.Now.AddDays(5));

            // Simulando serviços indisponíveis
            estetica2.EstacaoOcupada = true;
            hospedagem2.CapacidadeAtingida = true;

            // Lista contendo os dois subtipos
            List<Servico> servicos = new List<Servico>
            {
                estetica1,
                estetica2,
                hospedagem1,
                hospedagem2
            };

            CoordenadorServicos coordenador =
                new CoordenadorServicos(servicos);

            // Inscrição do handler no evento
            coordenador.NotificarIndisponibilidade += ExibirAviso;

            Console.WriteLine("===== VERIFICAÇÃO DE SERVIÇOS =====");

            coordenador.VerificarServicos();

            // Remoção da inscrição
            coordenador.NotificarIndisponibilidade -= ExibirAviso;

            Console.WriteLine("\n===== VERIFICAÇÃO ENCERRADA =====");
        }
    }
}

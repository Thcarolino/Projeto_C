using System;
using PetShop.Resolucoes.Exe07;

namespace PetShop.Resolucoes.Exe09
{
    public class GerenciadorAgendamentos
    {
        public static void Agendar(ServicoEstetica servico)
        {
            if (!servico.PodeAgendar())
            {
                throw new AtendimentoJaAgendadoException(
                    $"A estação {servico.EstacaoAtendimento} " +
                    "já está ocupada.");
            }

            servico.EstacaoOcupada = true;
        }

        public static void Agendar(ServicoHospedagem servico)
        {
            if (servico.CapacidadeAtingida)
            {
                throw new AtendimentoJaAgendadoException(
                    "Não existem vagas disponíveis no canil.");
            }

            if (!servico.PodeAgendar())
            {
                throw new InvalidOperationException(
                    "O prazo da hospedagem está expirado.");
            }

            // Simulação da reserva da última vaga disponível
            servico.CapacidadeAtingida = true;
        }
    }
}

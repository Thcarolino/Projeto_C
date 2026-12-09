using System;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe09;

namespace PetShop.Resolucoes.Exe07
{
    public class ServicoHospedagem : Servico
    {
        public DateTime DataPrevistaSaida { get; set; }

        public bool CapacidadeAtingida { get; set; }

        public ServicoHospedagem(string nome, string categoria,
            int anoCriacao, string codigoServico,
            DateTime dataPrevistaSaida)
            : base(nome, categoria, anoCriacao, codigoServico)
        {
            DataPrevistaSaida = dataPrevistaSaida;
            CapacidadeAtingida = false;
        }

        public override bool PodeAgendar()
        {
            return DataPrevistaSaida >= DateTime.Now
                && !CapacidadeAtingida;
        }

        public override string DescreverDisponibilidade()
        {
            if (DataPrevistaSaida < DateTime.Now)
            {
                return "Indisponível - Prazo expirado";
            }

            if (CapacidadeAtingida)
            {
                return "Reservado - Capacidade atingida";
            }

            return $"Disponível - Saída prevista: {DataPrevistaSaida:dd/MM/yyyy}";
        }

        // Implementação do método Agendar
        public override void Agendar()
        {
            if (CapacidadeAtingida)
            {
                throw new AtendimentoJaAgendadoException(
                 "Não existem vagas disponíveis para hospedagem.");
            }

            if (!PodeAgendar())
            {
                throw new InvalidOperationException(
                 "A data prevista de saída está expirada.");
            }

                 CapacidadeAtingida = true;
        }

    }
}

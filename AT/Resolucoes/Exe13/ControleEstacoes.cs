using System;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe07;
using PetShop.Resolucoes.Exe09;

namespace PetShop.Resolucoes.Exe13
{
    public class ControleEstacoes
    {
        public static bool EstacaoEmUso(
            List<Servico> servicos, ServicoEstetica atual)
        {
            foreach (Servico servico in servicos)
            {
                if (servico is ServicoEstetica outro
                    && outro.CodigoServico != atual.CodigoServico
                    && outro.EstacaoOcupada
                    && string.Equals(
                        outro.EstacaoAtendimento,
                        atual.EstacaoAtendimento,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public static void VerificarOcupacao(
            List<Servico> servicos, Servico servico)
        {
            if (servico is ServicoEstetica estetica
                && EstacaoEmUso(servicos, estetica))
            {
                throw new AtendimentoJaAgendadoException(
                    "A estação está ocupada por outro serviço.");
            }
        }
    }
}

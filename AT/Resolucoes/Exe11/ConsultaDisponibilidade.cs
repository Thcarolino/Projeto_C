using System;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe07;
using PetShop.Resolucoes.Exe13;
namespace PetShop.Resolucoes.Exe11
{
    public class ConsultaDisponibilidade
    {
        public static Servico? LocalizarServico(
            List<Servico> servicos, string codigo)
        {
            foreach (Servico servico in servicos)
            {
                if (servico.CodigoServico == codigo)
                {
                    return servico;
                }
            }

            return null;
        }

        public static ResultadoDisponibilidade? BuscarPorCodigo(
            List<Servico> servicos, string codigo)
        {
            Servico? servico =
                LocalizarServico(servicos, codigo);

            if (servico == null)
            {
                return null;
            }

            EstadoDisponibilidade estado = servico switch
            {
                _ when servico.PodeAgendar() =>
                    EstadoDisponibilidade.Disponivel,

                ServicoEstetica =>
                    EstadoDisponibilidade.EmAtendimento,

                ServicoHospedagem =>
                    EstadoDisponibilidade.Reservado,

                _ => throw new InvalidOperationException(
                    "Tipo de serviço desconhecido.")
            };

            return new ResultadoDisponibilidade(
                servico.CodigoServico,
                servico.Nome,
                estado,
                servico.DescreverDisponibilidade());
        }

        public static string FormatarResultado(
            ResultadoDisponibilidade? resultado)
        {
            return resultado switch
            {
                null =>
                    "Serviço não encontrado.",

                { Estado: EstadoDisponibilidade.Disponivel } =>
                    $"O serviço {resultado.Nome} está disponível.",

                { Estado: EstadoDisponibilidade.EmAtendimento } =>
                    $"O serviço {resultado.Nome} está em atendimento.",

                { Estado: EstadoDisponibilidade.Reservado } =>
                    $"O serviço {resultado.Nome} está reservado.",

                _ => "Estado de disponibilidade desconhecido."
            };
        }
    }
}



using System;

namespace Estacionamento
{
    public class VeiculoAvulso : Veiculo
    {
        private decimal valorPorHora;

        public VeiculoAvulso(string placa,
                            DateTime horarioEntrada,
                            string tipo,
                            decimal valorPorHora)
            : base(placa, horarioEntrada, tipo)
        {
            this.valorPorHora = valorPorHora;
        }

        public override decimal CalcularValorPago(DateTime horarioSaida)
        {
            TimeSpan permanencia = horarioSaida - HorarioEntrada;

            double horas = permanencia.TotalHours;

            decimal horasCobradas = (decimal)Math.Ceiling(horas);

            ValorPago = horasCobradas * valorPorHora;

            return ValorPago;
        }
    }
}

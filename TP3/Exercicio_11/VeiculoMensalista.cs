
using System;

namespace Estacionamento
{
    public class VeiculoMensalista : Veiculo
    {
        private decimal valorMensal;

        public VeiculoMensalista(string placa,
                                DateTime horarioEntrada,
                                string tipo,
                                decimal valorMensal)
            : base(placa, horarioEntrada, tipo)
        {
            this.valorMensal = valorMensal;
        }

        public override decimal CalcularValorPago(DateTime horarioSaida)
        {
            ValorPago = valorMensal;

            return ValorPago;
        }
    }
}

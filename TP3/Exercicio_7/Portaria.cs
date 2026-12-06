
using System;

namespace Estacionamento
{
    public class Portaria
    {
        // Inscrição no evento:
        public void MonitorarVeiculo(Veiculo veiculo)
        {
            veiculo.SaidaRegistrada += RegistrarLog;
        }

        // Método executado quando o evento é disparado:
        private void RegistrarLog(Veiculo veiculo)
        {
            Console.WriteLine(
                $"[PORTARIA] Saída registrada | " +
                $"Placa: {veiculo.Placa} | " +
                $"Valor pago: R$ {veiculo.ValorPago:F2}"
            );
        }
    }
}

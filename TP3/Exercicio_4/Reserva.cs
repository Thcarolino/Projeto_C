
using System;

namespace Estacionamento
{
    public class Reserva : IMonitoravel
    {
        public string Placa;
        public int NumeroVaga;
        public DateTime HorarioReserva;

        public Reserva(string placa,
                       int numeroVaga,
                       DateTime horarioReserva)
        {
            Placa = placa;
            NumeroVaga = numeroVaga;
            HorarioReserva = horarioReserva;
        }

        public string ObterStatus()
        {
            return $"Reserva: {Placa} | Vaga: {NumeroVaga} | Horário: {HorarioReserva:dd/MM/yyyy HH:mm} | Aguardando chegada";
        }
    }
}

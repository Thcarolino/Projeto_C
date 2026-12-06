
using System;

namespace Estacionamento
{
    public class ConversorMinutos
    {
        public static bool TentarConverterMinutos(
            string entrada,
            out int minutos)
        {
            return int.TryParse(entrada, out minutos);
        }
    }
}

using System;

namespace PetShop.Resolucoes.Exe02
{
    public class CalculoDias
    {
        public static void Executar()
        {
            int dataPrevista = 10;
            int dataReal = 15;

            int diasAtraso = dataReal - dataPrevista;
            bool houveAtraso = diasAtraso > 0;

            Console.WriteLine($"Data prevista: {dataPrevista}");
            Console.WriteLine($"Data real: {dataReal}");
            Console.WriteLine($"Dias de atraso: {diasAtraso}");
            Console.WriteLine($"Houve atraso? {houveAtraso}");
        }
    }
}

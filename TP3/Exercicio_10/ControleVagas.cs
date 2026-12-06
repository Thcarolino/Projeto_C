
using System;

namespace Estacionamento
{
    public class ControleVagas
    {
        // Método para contar as vagas ocupadas:
        public static int ContarVagasOcupadas(bool[,] vagas)
        {
            int total = 0;

            for (int i = 0; i < vagas.GetLength(0); i++)
            {
                for (int j = 0; j < vagas.GetLength(1); j++)
                {
                    if (vagas[i, j])
                    {
                        total++;
                    }
                }
            }

            return total;
        }

        // Método para exibir a ocupação por andar:
        public static void ExibirOcupacaoPorAndar(bool[,] vagas)
        {
            for (int i = 0; i < vagas.GetLength(0); i++)
            {
                int ocupadas = 0;

                Console.Write($"Andar {i + 1}: ");

                for (int j = 0; j < vagas.GetLength(1); j++)
                {
                    if (vagas[i, j])
                    {
                        ocupadas++;

                        Console.Write("[X] ");
                    }
                    else
                    {
                        Console.Write("[L] ");
                    }
                }

                Console.WriteLine($"| Ocupadas: {ocupadas}");
            }
        }
    }
}

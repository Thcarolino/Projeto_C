using System;

namespace PetShop.Resolucoes.Exe03
{
    public class CalculadoraPenalidade
    {
        public static void Executar()
        {
            const decimal valorPorDia = 10.00m;

            Console.WriteLine("===== SISTEMA DE PENALIDADES =====");

            while (true)
            {
                Console.Write("\nInforme os dias de atraso (-1 para sair): ");
                int diasAtraso = Convert.ToInt32(Console.ReadLine());

                if (diasAtraso == -1)
                {
                    break;
                }

                if (diasAtraso < 0)
                {
                    Console.WriteLine("Quantidade de dias inválida.");
                    continue;
                }

                Console.Write("Informe a quantidade de atrasos anteriores: ");
                int atrasosAnteriores = Convert.ToInt32(Console.ReadLine());

                if (atrasosAnteriores < 0)
                {
                    Console.WriteLine("Quantidade de atrasos inválida.");
                    continue;
                }

                decimal penalidade = diasAtraso * valorPorDia;

                if (atrasosAnteriores >= 2)
                {
                    penalidade *= 2;
                }

                string situacao;

                if (atrasosAnteriores == 0)
                {
                    situacao = "Regular";
                }
                else if (atrasosAnteriores == 1)
                {
                    situacao = "Em alerta";
                }
                else
                {
                    situacao = "Suspenso";
                }

                Console.WriteLine("\n===== RESULTADO =====");
                Console.WriteLine($"Dias de atraso: {diasAtraso}");
                Console.WriteLine($"Atrasos anteriores: {atrasosAnteriores}");
                Console.WriteLine($"Penalidade: R$ {penalidade:F2}");
                Console.WriteLine($"Situação do tutor: {situacao}");
            }

            Console.WriteLine("\nSistema encerrado.");
        }
    }
}

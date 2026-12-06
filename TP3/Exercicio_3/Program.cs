
using System;
using System.Collections.Generic;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        DateTime horarioSaida = DateTime.Now;

        // Lista de veículos avulsos e mensalistas:
        List<Veiculo> veiculos = new List<Veiculo>()
        {
            new VeiculoAvulso(
                "ABC1D23",
                horarioSaida.AddHours(-2.5),
                "Carro",
                5.00m
            ),

            new VeiculoMensalista(
                "DEF2A34",
                horarioSaida.AddHours(-8),
                "Carro",
                150.00m
            ),

            new VeiculoAvulso(
                "GHI3B45",
                horarioSaida.AddHours(-3.2),
                "Moto",
                3.00m
            ),

            new VeiculoMensalista(
                "JKL4C56",
                horarioSaida.AddHours(-5),
                "Caminhonete",
                200.00m
            ),

            new VeiculoAvulso(
                "MNO5D67",
                horarioSaida.AddHours(-4.5),
                "Carro",
                5.00m
            )
        };

        decimal receitaTotal = 0;

        Console.WriteLine("===== RELATÓRIO DE SAÍDAS =====");

        foreach (Veiculo veiculo in veiculos)
        {
            decimal valor = veiculo.CalcularValorPago(horarioSaida);

            receitaTotal += valor;

            Console.WriteLine($"Placa: {veiculo.Placa}");
            Console.WriteLine($"Tipo: {veiculo.Tipo}");
            Console.WriteLine($"Valor pago: R$ {valor:F2}");
            Console.WriteLine("------------------------------");
        }

        Console.WriteLine($"Receita total: R$ {receitaTotal:F2}");
    }
}

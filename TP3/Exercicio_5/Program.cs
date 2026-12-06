
using System;
using System.Collections.Generic;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        DateTime horarioSaida = DateTime.Now;

        // Lista de veículos do Exercício 3:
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

        Console.WriteLine("===== LISTA ORIGINAL =====");

        ExibirVeiculos(veiculos, horarioSaida);

        // Ordenação utilizando expressão lambda:
        veiculos.Sort((a, b) =>
            b.CalcularValorPago(horarioSaida).CompareTo(
                a.CalcularValorPago(horarioSaida)
            )
        );

        Console.WriteLine("\n===== LISTA ORDENADA =====");

        ExibirVeiculos(veiculos, horarioSaida);

        // Busca utilizando expressão lambda:
        decimal valorLimite = 100.00m;

        Veiculo? encontrado = veiculos.Find(v =>
            v.CalcularValorPago(horarioSaida) > valorLimite
        );

        Console.WriteLine("\n===== RESULTADO DA BUSCA =====");

        if (encontrado != null)
        {
            Console.WriteLine($"Placa: {encontrado.Placa}");
            Console.WriteLine($"Tipo: {encontrado.Tipo}");
            Console.WriteLine($"Valor pago: R$ {encontrado.ValorPago:F2}");
        }
        else
        {
            Console.WriteLine("Nenhum veículo encontrado.");
        }
    }

    static void ExibirVeiculos(List<Veiculo> veiculos,
                               DateTime horarioSaida)
    {
        foreach (Veiculo veiculo in veiculos)
        {
            decimal valor = veiculo.CalcularValorPago(horarioSaida);

            Console.WriteLine($"Placa: {veiculo.Placa}");
            Console.WriteLine($"Tipo: {veiculo.Tipo}");
            Console.WriteLine($"Valor pago: R$ {valor:F2}");
            Console.WriteLine("------------------------------");
        }
    }
}

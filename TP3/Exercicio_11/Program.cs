
using System;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        // Demonstrando tipos de valor:
        Console.WriteLine("===== TIPOS DE VALOR =====");

        double valorPago1 = 50.00;
        double valorPago2 = valorPago1;

        valorPago2 = 100.00;

        Console.WriteLine($"Valor 1: R$ {valorPago1:F2}");
        Console.WriteLine($"Valor 2: R$ {valorPago2:F2}");

        // Demonstrando tipos de referência:
        Console.WriteLine("\n===== TIPOS DE REFERÊNCIA =====");

        Veiculo veiculo1 = new VeiculoAvulso(
            "ABC1D23",
            DateTime.Now,
            "Carro",
            5.00m
        );

        Veiculo veiculo2 = veiculo1;

        veiculo2.Placa = "XYZ9A87";

        Console.WriteLine($"Placa do veículo 1: {veiculo1.Placa}");
        Console.WriteLine($"Placa do veículo 2: {veiculo2.Placa}");

        // Demonstrando a utilização de struct:
        Console.WriteLine("\n===== STRUCT POSICAOVAGA =====");

        PosicaoVaga posicao1 = new PosicaoVaga(1, 3);

        PosicaoVaga posicao2 = posicao1;

        posicao2.Andar = 2;
        posicao2.NumeroVaga = 5;

        Console.WriteLine(
            $"Posição 1: Andar {posicao1.Andar}, " +
            $"Vaga {posicao1.NumeroVaga}"
        );

        Console.WriteLine(
            $"Posição 2: Andar {posicao2.Andar}, " +
            $"Vaga {posicao2.NumeroVaga}"
        );
    }
}


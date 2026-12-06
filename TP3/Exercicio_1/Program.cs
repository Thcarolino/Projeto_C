
using System;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        DateTime horarioSaida = DateTime.Now;

        VeiculoAvulso veiculo1 = new VeiculoAvulso(
            "ABC1D23",
            horarioSaida.AddHours(-2.5),
            "Carro",
            5.00m
        );

        VeiculoAvulso veiculo2 = new VeiculoAvulso(
            "XYZ9A87",
            horarioSaida.AddHours(-3.2),
            "Moto",
            3.00m
        );

        Console.WriteLine("===== VEÍCULOS AVULSOS =====");

        ExibirVeiculo(veiculo1, horarioSaida);
        ExibirVeiculo(veiculo2, horarioSaida);
    }

    static void ExibirVeiculo(VeiculoAvulso veiculo,
                             DateTime horarioSaida)
    {
        veiculo.CalcularValorPago(horarioSaida);

        Console.WriteLine($"Placa: {veiculo.Placa}");
        Console.WriteLine($"Tipo: {veiculo.Tipo}");
        Console.WriteLine($"Entrada: {veiculo.HorarioEntrada}");
        Console.WriteLine($"Saída: {horarioSaida}");
        Console.WriteLine($"Valor pago: R$ {veiculo.ValorPago:F2}");
        Console.WriteLine("------------------------------");
    }
}
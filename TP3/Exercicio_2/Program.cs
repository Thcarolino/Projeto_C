
using System;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        DateTime horarioSaida = DateTime.Now;

        Veiculo avulso = new VeiculoAvulso(
            "ABC1D23",
            horarioSaida.AddHours(-2.5),
            "Carro",
            5.00m
        );

        Veiculo mensalista = new VeiculoMensalista(
            "XYZ9A87",
            horarioSaida.AddHours(-8),
            "Caminhonete",
            150.00m
        );

        Console.WriteLine("===== VEÍCULO AVULSO =====");

        ExibirVeiculo(avulso, horarioSaida);

        Console.WriteLine("===== VEÍCULO MENSALISTA =====");

        ExibirVeiculo(mensalista, horarioSaida);
    }

    static void ExibirVeiculo(Veiculo veiculo,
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

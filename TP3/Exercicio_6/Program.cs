
using System;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        DateTime horarioSaida = DateTime.Now;

        // Criando um veículo avulso:
        Veiculo avulso = new VeiculoAvulso(
            "ABC1D23",
            horarioSaida.AddHours(-2.5),
            "Carro",
            5.00m
        );

        // Criando um veículo mensalista:
        Veiculo mensalista = new VeiculoMensalista(
            "XYZ9A87",
            horarioSaida.AddHours(-8),
            "Caminhonete",
            150.00m
        );

        // Criando a portaria:
        Portaria portaria = new Portaria();

        // Inscrevendo a portaria nos eventos:
        portaria.MonitorarVeiculo(avulso);
        portaria.MonitorarVeiculo(mensalista);

        Console.WriteLine("===== REGISTRO DE SAÍDAS =====");

        // Registrando a saída do veículo avulso:
        Console.WriteLine("\nRegistrando saída do veículo avulso:");
        avulso.RegistrarSaida(horarioSaida);

        // Registrando a saída do veículo mensalista:
        Console.WriteLine("\nRegistrando saída do veículo mensalista:");
        mensalista.RegistrarSaida(horarioSaida);

        Console.WriteLine("\n===== REGISTROS FINALIZADOS =====");
    }
}



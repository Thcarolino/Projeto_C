
using System;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        // Criando um veículo avulso:
        Veiculo veiculo = new VeiculoAvulso(
            "ABC1D23",
            DateTime.Now.AddHours(-2),
            "Carro",
            5.00m
        );

        // Criando uma reserva:
        Reserva reserva = new Reserva(
            "XYZ9A87",
            15,
            DateTime.Now.AddHours(3)
        );

        // Criando um objeto não monitorável:
        string objetoComum = "Teste de monitoramento";

        Console.WriteLine("===== PAINEL DE MONITORAMENTO =====");

        Console.WriteLine("\nTeste 1 - Veículo:");
        ExibirStatus(veiculo);

        Console.WriteLine("\nTeste 2 - Reserva:");
        ExibirStatus(reserva);

        Console.WriteLine("\nTeste 3 - Objeto comum:");
        ExibirStatus(objetoComum);
    }

    static void ExibirStatus(object objeto)
    {
        if (objeto is IMonitoravel)
        {
            IMonitoravel? monitoravel = objeto as IMonitoravel;

            if (monitoravel != null)
            {
                Console.WriteLine(monitoravel.ObterStatus());
            }
        }
        else
        {
            Console.WriteLine("Este objeto não implementa IMonitoravel.");
        }
    }
}


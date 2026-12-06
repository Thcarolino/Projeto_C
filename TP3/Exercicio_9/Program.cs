
using System;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== CONVERSÃO DE MINUTOS =====");

        // Teste com número válido:
        TestarConversao("120");

        // Teste com texto não numérico:
        TestarConversao("abc");

        // Teste com string vazia:
        TestarConversao("");
    }

    static void TestarConversao(string entrada)
    {
        Console.WriteLine($"\nEntrada: \"{entrada}\"");

        bool sucesso = ConversorMinutos.TentarConverterMinutos(
            entrada,
            out int minutos
        );

        if (sucesso)
        {
            Console.WriteLine("Conversão realizada com sucesso!");
            Console.WriteLine($"Minutos: {minutos}");
        }
        else
        {
            Console.WriteLine("Não foi possível converter o valor.");
            Console.WriteLine("Informe um número inteiro válido.");
        }

        Console.WriteLine("------------------------------");
    }
}



using System;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        // Matriz com 3 andares e 5 vagas por andar:
        bool[,] vagas = new bool[3, 5]
        {
            { true, false, true, false, true },
            { false, true, false, true, false },
            { true, true, false, true, true }
        };

        Console.WriteLine("===== OCUPAÇÃO DO ESTACIONAMENTO =====");

        Console.WriteLine("\nLegenda:");
        Console.WriteLine("[X] - Vaga ocupada");
        Console.WriteLine("[L] - Vaga livre");

        Console.WriteLine("\n===== OCUPAÇÃO POR ANDAR =====");

        ControleVagas.ExibirOcupacaoPorAndar(vagas);

        // Calculando os totais:
        int totalOcupadas =
            ControleVagas.ContarVagasOcupadas(vagas);

        int totalVagas = vagas.Length;

        int totalLivres = totalVagas - totalOcupadas;

        Console.WriteLine("\n===== RESUMO GERAL =====");

        Console.WriteLine($"Total de andares: {vagas.GetLength(0)}");
        Console.WriteLine($"Vagas por andar: {vagas.GetLength(1)}");
        Console.WriteLine($"Total de vagas: {totalVagas}");
        Console.WriteLine($"Vagas ocupadas: {totalOcupadas}");
        Console.WriteLine($"Vagas livres: {totalLivres}");
    }
}


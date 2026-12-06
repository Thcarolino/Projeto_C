
using System;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        // Criando o gerenciador de vagas:
        GerenciadorVagas gerenciador = new GerenciadorVagas();

        // Criando o primeiro veículo:
        Veiculo veiculo1 = new VeiculoAvulso(
            "ABC1D23",
            DateTime.Now,
            "Carro",
            5.00m
        );

        // Criando o segundo veículo:
        Veiculo veiculo2 = new VeiculoMensalista(
            "XYZ9A87",
            DateTime.Now,
            "Caminhonete",
            150.00m
        );

        Console.WriteLine("===== REGISTRO DE ENTRADAS =====");

        try
        {
            Console.WriteLine("\nRegistrando o primeiro veículo:");

            gerenciador.RegistrarEntrada(veiculo1, 3);

            Console.WriteLine("\nRegistrando o segundo veículo:");

            gerenciador.RegistrarEntrada(veiculo2, 3);
        }
        catch (VagaIndisponivelException ex)
        {
            Console.WriteLine($"[AVISO] {ex.Message}");

            Console.WriteLine(
                "Por favor, escolha outra vaga disponível."
            );
        }
        finally
        {
            Console.WriteLine(
                "\nTentativa de registro concluída, com sucesso ou não."
            );
        }

        // Conferindo as vagas após as tentativas:
        gerenciador.ExibirVagasOcupadas();

        Console.WriteLine("\n===== PROGRAMA FINALIZADO =====");
    }
}


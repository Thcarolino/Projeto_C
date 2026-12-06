
using System;
using System.Collections.Generic;
using Estacionamento;

class Program
{
    static void Main(string[] args)
    {
        DateTime horarioSaida = DateTime.Now;

        // Delegate Action para padronizar os logs:
        Action<string> log = mensagem =>
            Console.WriteLine($"[LOG] {mensagem}");

        // Lista de veículos:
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

        log("Lista de veículos criada com sucesso.");

        // Calculando os valores pagos:
        foreach (Veiculo veiculo in veiculos)
        {
            veiculo.CalcularValorPago(horarioSaida);
        }

        log("Valores dos veículos calculados.");

        // Delegate Func para definir o critério:
        decimal valorLimite = 14.00m;

        Func<Veiculo, bool> criterio = v =>
            v is VeiculoAvulso &&
            v.ValorPago > valorLimite;

        // Aplicando o filtro:
        List<Veiculo> filtrados =
            FiltrarVeiculos(veiculos, criterio);

        log($"Filtragem concluída: {filtrados.Count} veículos encontrados.");

        Console.WriteLine("\n===== VEÍCULOS FILTRADOS =====");

        foreach (Veiculo veiculo in filtrados)
        {
            Console.WriteLine($"Placa: {veiculo.Placa}");
            Console.WriteLine($"Tipo: {veiculo.Tipo}");
            Console.WriteLine($"Valor pago: R$ {veiculo.ValorPago:F2}");
            Console.WriteLine("------------------------------");
        }

        // Reaproveitando o evento do Exercício 6:
        Portaria portaria = new Portaria();

        foreach (Veiculo veiculo in filtrados)
        {
            portaria.MonitorarVeiculo(veiculo);

            veiculo.SaidaRegistrada += v =>
                log($"Evento de saída disparado para {v.Placa}.");
        }

        Console.WriteLine("\n===== REGISTRO DE SAÍDAS =====");

        foreach (Veiculo veiculo in filtrados)
        {
            veiculo.RegistrarSaida(horarioSaida);
        }

        log("Processamento finalizado.");
    }

    // Método genérico de filtragem por critério:
    static List<Veiculo> FiltrarVeiculos(
        List<Veiculo> veiculos,
        Func<Veiculo, bool> criterio)
    {
        List<Veiculo> resultado = new List<Veiculo>();

        foreach (Veiculo veiculo in veiculos)
        {
            if (criterio(veiculo))
            {
                resultado.Add(veiculo);
            }
        }

        return resultado;
    }
}


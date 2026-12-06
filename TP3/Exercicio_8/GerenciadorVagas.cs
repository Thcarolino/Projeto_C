
using System;
using System.Collections.Generic;

namespace Estacionamento
{
    public class GerenciadorVagas
    {
        // Coleção de vagas ocupadas:
        private Dictionary<int, Veiculo> vagasOcupadas =
            new Dictionary<int, Veiculo>();

        // Método para registrar a entrada:
        public void RegistrarEntrada(Veiculo veiculo, int numeroVaga)
        {
            if (vagasOcupadas.ContainsKey(numeroVaga))
            {
                throw new VagaIndisponivelException(
                    $"A vaga {numeroVaga} já está ocupada."
                );
            }

            vagasOcupadas.Add(numeroVaga, veiculo);

            Console.WriteLine(
                $"Entrada registrada com sucesso! " +
                $"Placa: {veiculo.Placa} | Vaga: {numeroVaga}"
            );
        }

        // Método para exibir as vagas ocupadas:
        public void ExibirVagasOcupadas()
        {
            Console.WriteLine("\n===== VAGAS OCUPADAS =====");

            foreach (var vaga in vagasOcupadas)
            {
                Console.WriteLine(
                    $"Vaga: {vaga.Key} | Placa: {vaga.Value.Placa}"
                );
            }
        }
    }
}

using System;
using PetShop.Resolucoes.Exe07;

namespace PetShop.Resolucoes.Exe06
{
    public class TesteServico
    {
        public static void Executar()
        {
            Servico servico = new ServicoEstetica(
                "Banho e Tosa Completo",
                "Estética",
                2023,
                "6281cd",
                "Estação 01");

            Console.WriteLine("===== SERVIÇO CADASTRADO =====");
            Console.WriteLine(servico);

            Console.WriteLine("\n===== TESTE DE ANO VÁLIDO =====");

            servico.AnoCriacao = 2025;

            Console.WriteLine($"Ano armazenado: {servico.AnoCriacao}");

            Console.WriteLine("\n===== TESTE DE ANO FUTURO =====");

            int anoFuturo = DateTime.Now.Year + 5;

            Console.WriteLine($"Tentando atribuir o ano: {anoFuturo}");

            servico.AnoCriacao = anoFuturo;

            Console.WriteLine($"Ano armazenado: {servico.AnoCriacao}");

            Console.WriteLine("\n===== SERVIÇO ATUALIZADO =====");
            Console.WriteLine(servico);
        }
    }
}

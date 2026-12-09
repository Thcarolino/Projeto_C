using System;
using System.Collections.Generic;
using System.IO;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe07;
using PetShop.Resolucoes.Exe09;

namespace PetShop.Resolucoes.Exe11
{
    public class TesteColecoes
    {
        public static void Executar()
        {
            string caminho = "AT/Resolucoes/Exe11/servicos.json";

Console.WriteLine("===== PERSISTÊNCIA DE SERVIÇOS =====");
Console.WriteLine("1 - Criar e salvar serviços");
Console.WriteLine("2 - Carregar serviços do JSON");

Console.Write("Escolha uma opção: ");

string? opcao = Console.ReadLine();

if (opcao == "2")
{
    List<Servico> servicosCarregados =
        PersistenciaServicos.Carregar(caminho);

    Console.WriteLine(
        $"Serviços recuperados: {servicosCarregados.Count}");

    foreach (Servico servico in servicosCarregados)
    {
        Console.WriteLine();
        Console.WriteLine(servico);
        Console.WriteLine(servico.DescreverDisponibilidade());
        Console.WriteLine($"Tipo: {servico.GetType().Name}");
    }

    var gruposCarregados =
        CatalogoServicos.AgruparPorCategoria(servicosCarregados);

    CatalogoServicos.ExibirCategorias(gruposCarregados);
    ConsultarServicos(servicosCarregados);
    FiltrarPorCategoria(servicosCarregados);

    return;
}

if (opcao != "1")
{
    Console.WriteLine("Opção inválida!");
    return;
}
            List<Servico> servicos = new List<Servico>
            {
                new ServicoEstetica(
                    "Banho e Tosa",
                    "Estética",
                    2024,
                    "1234567890123",
                    "Corredor A - Posição 01"),

                new ServicoEstetica(
                    "Banho Simples",
                    "Estética",
                    2022,
                    "1234567890124",
                    "Corredor A - Posição 02"),

                new ServicoEstetica(
                    "Tosa Higiênica",
                    "Estética",
                    2023,
                    "1234567890125",
                    "Corredor B - Posição 01"),

                new ServicoHospedagem(
                    "Hospedagem Diária",
                    "Hospedagem",
                    2025,
                    "9876543210123",
                    DateTime.Now.AddDays(3)),

                new ServicoHospedagem(
                    "Hospedagem Premium",
                    "Hospedagem",
                    2024,
                    "9876543210124",
                    DateTime.Now.AddDays(5))
            };
           
 // Simulando estados de indisponibilidade
if (servicos[1] is ServicoEstetica estetica)
{
    estetica.EstacaoOcupada = true;
}

if (servicos[4] is ServicoHospedagem hospedagem)
{
    hospedagem.CapacidadeAtingida = true;
}

    
            Dictionary<string, List<Servico>> grupos =
                CatalogoServicos.AgruparPorCategoria(servicos);

            CatalogoServicos.ExibirCategorias(grupos);

Console.WriteLine("\n===== SALVANDO SERVIÇOS =====");

PersistenciaServicos.Salvar(servicos, caminho);

Console.WriteLine($"Arquivo: {Path.GetFullPath(caminho)}");
ConsultarServicos(servicos);
FiltrarPorCategoria(servicos);
        }

// Consulta de disponibilidade
public static void ConsultarServicos(List<Servico> servicos)
{
    Console.WriteLine("\n===== CONSULTA DE DISPONIBILIDADE =====");
    Console.WriteLine("Digite uma linha vazia para sair.");

    while (true)
    {
        Console.Write("\nInforme o código do serviço: ");

        string? entrada = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(entrada))
        {
            break;
        }

        if (!ValidadorCodigoServico.TryValidarCodigo(
            entrada, out string codigoValido))
        {
            Console.WriteLine("Código inválido!");
            continue;
        }

        ResultadoDisponibilidade? resultado =
            ConsultaDisponibilidade.BuscarPorCodigo(
                servicos, codigoValido);

        string mensagem =
            ConsultaDisponibilidade.FormatarResultado(resultado);

        Console.WriteLine(mensagem);

        if (resultado != null)
        {
            Console.WriteLine($"Código: {resultado.CodigoServico}");
            Console.WriteLine($"Detalhes: {resultado.Descricao}");
        }
    }

    Console.WriteLine("\nConsulta encerrada.");
}

// Filtro por categoria
public static void FiltrarPorCategoria(List<Servico> servicos)
{
    Console.WriteLine("\n===== FILTRO POR CATEGORIA =====");
    Console.WriteLine("Digite uma linha vazia para sair.");

    while (true)
    {
        Console.Write("\nInforme a categoria: ");

        string? categoria = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(categoria))
        {
            break;
        }

        FiltroServicos.FiltrarEExibir(
            servicos, categoria.Trim());
    }

    Console.WriteLine("\nFiltro encerrado.");
}
    }
}
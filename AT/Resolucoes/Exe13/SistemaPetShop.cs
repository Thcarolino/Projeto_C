using System;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe07;
using PetShop.Resolucoes.Exe09;
using PetShop.Resolucoes.Exe11;

namespace PetShop.Resolucoes.Exe13
{
    public class SistemaPetShop
    {
        private readonly List<Servico> servicos =
            new List<Servico>();

        public static void Executar()
        {
            SistemaPetShop sistema = new SistemaPetShop();

            sistema.Iniciar();
        }

        private void Iniciar()
        {
            bool executando = true;

            while (executando)
            {
                ExibirMenu();

                string? opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        CadastroServicos.Cadastrar(servicos);
                        break;

                    case "2":
                        ListarServicos();
                        break;

                    case "3":
                        AgendarServico();
                        break;

                    case "4":
                        BuscarServico();
                        break;

                    case "0":
                    case null:
                        executando = false;
                        Console.WriteLine("\nSistema encerrado!");
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida!");
                        break;
                }
            }
        }

        private void ExibirMenu()
        {
            Console.WriteLine(
                "\n===== SISTEMA REDE DE PET SHOPS =====");

            Console.WriteLine(
                $"Serviços cadastrados: {servicos.Count}");

            Console.WriteLine("1 - Cadastrar serviço");
            Console.WriteLine("2 - Listar serviços");
            Console.WriteLine("3 - Agendar serviço");
            Console.WriteLine("4 - Buscar serviço pelo código");
            Console.WriteLine("0 - Encerrar sistema");

            Console.Write("\nEscolha uma opção: ");
        }

        private void ListarServicos()
        {
            Console.WriteLine("\n===== SERVIÇOS CADASTRADOS =====");

            if (servicos.Count == 0)
            {
                Console.WriteLine("Nenhum serviço cadastrado.");
                return;
            }

            foreach (Servico servico in servicos)
            {
                Console.WriteLine("\n------------------------------");

                Console.WriteLine(servico);

                Console.WriteLine(
                    $"Disponibilidade: {servico.DescreverDisponibilidade()}");
                    if (servico is ServicoEstetica estetica
                        && ControleEstacoes.EstacaoEmUso(servicos, estetica))
                    {
                     Console.WriteLine(
                            "Atenção: estação ocupada por outro serviço.");
                    }
            }

                Console.WriteLine(
                                $"\nTotal de serviços: {servicos.Count}");
        }

// Solicita ao usuário o código de um serviço e retorna o objeto correspondente.
private Servico? SolicitarServico()
{
    Console.Write("Informe o código do serviço: ");

    if (!ValidadorCodigoServico.TryValidarCodigo(
        Console.ReadLine(), out string codigo))
    {
        Console.WriteLine("Código inválido!");
        return null;
    }

    Servico? servico =
        ConsultaDisponibilidade.LocalizarServico(
            servicos, codigo);

    if (servico == null)
    {
        Console.WriteLine("Serviço não encontrado.");
    }

    return servico;
}

// Busca um serviço pelo código informado pelo usuário e exibe suas informações.
private void BuscarServico()
{
    Console.WriteLine("\n===== BUSCA DE SERVIÇO =====");

    Servico? servico = SolicitarServico();

    if (servico == null)
    {
        return;
    }

    Console.WriteLine("\nServiço encontrado!");
    Console.WriteLine(servico);

    ResultadoDisponibilidade? resultado =
        ConsultaDisponibilidade.BuscarPorCodigo(
            servicos, servico.CodigoServico);

    Console.WriteLine(
        ConsultaDisponibilidade.FormatarResultado(resultado));

    if (resultado != null)
    {
        Console.WriteLine(
            $"Detalhes: {resultado.Descricao}");
    }

    if (servico is ServicoEstetica estetica
        && ControleEstacoes.EstacaoEmUso(servicos, estetica))
    {
        Console.WriteLine(
            "Atenção: estação ocupada por outro serviço.");
    }
}

// Método para agendar um serviço, verificando se a estação está ocupada e tratando possíveis exceções.
private void AgendarServico()
{
    Console.WriteLine("\n===== AGENDAMENTO DE SERVIÇO =====");

    Servico? servico = SolicitarServico();

    if (servico == null)
    {
        return;
    }

    try
    {
        ControleEstacoes.VerificarOcupacao(
            servicos, servico);

        GerenciadorAgendamentos.Agendar(servico);

        Console.WriteLine(
            "\nAgendamento realizado com sucesso!");

        Console.WriteLine(
            $"Serviço: {servico.Nome}");

        Console.WriteLine(
            $"Disponibilidade: {servico.DescreverDisponibilidade()}");
    }
    catch (AtendimentoJaAgendadoException ex)
    {
        Console.WriteLine($"\nAviso: {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"\nErro: {ex.Message}");
    }
    finally
    {
        Console.WriteLine(
            "\nOperação de agendamento finalizada.");
    }
}
    }
}

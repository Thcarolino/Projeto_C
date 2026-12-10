using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using PetShop.Resolucoes.Exe03;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe07;
using PetShop.Resolucoes.Exe09;
using PetShop.Resolucoes.Exe10;
using PetShop.Resolucoes.Exe11;

namespace PetShop.Resolucoes.Exe13
{
    public class SistemaPetShop
    {
        
        private readonly List<Servico> servicos = new List<Servico>();

        private const string caminhoJson = "AT/Resolucoes/Exe13/servicos.json";

        public event EventHandler<ItemProcessadoEventArgs>? ItemProcessado;

        private readonly RegistroAcoes registroAcoes = new RegistroAcoes();


public SistemaPetShop()
{
    ItemProcessado += registroAcoes.RegistrarLog;

    ItemProcessado += registroAcoes.ContabilizarAcao;
}


protected virtual void OnItemProcessado(Servico servico)
{
    ItemProcessadoEventArgs argumentos =
        new ItemProcessadoEventArgs(
            servico, DateTime.Now);

    ItemProcessado?.Invoke(this, argumentos);
}


private void ConsultarAcoesDoDia()
{
    Console.WriteLine("\n===== AÇÕES DO DIA =====");

    Console.WriteLine(
        $"Data: {DateTime.Today:dd/MM/yyyy}");

    Console.WriteLine(
        $"Agendamentos nesta execução: " +
        $"{registroAcoes.ConsultarTotalHoje()}");
}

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

                    case "5":
                        SalvarServicos();
                        break;

                    case "6":
                        CarregarServicos();
                        break;

                    case "7":
                        ConsultarCategorias();
                        break;

                    case "8":
                        FiltrarServicos();
                        break;

                    case "9":
                        ConsultarMapaEstacoes();
                        break;

                    case "10":
                        CalculadoraPenalidade.Executar();
                        break;

                    case "11":
                        ConsultarAcoesDoDia();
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
            Console.WriteLine("5 - Salvar serviços em JSON");
            Console.WriteLine("6 - Carregar serviços do JSON");
            Console.WriteLine("7 - Consultar serviços por categoria");
            Console.WriteLine("8 - Filtrar e ordenar serviços");
            Console.WriteLine("9 - Consultar mapa de estações");
            Console.WriteLine("10 - Calcular penalidades");
            Console.WriteLine("11 - Consultar ações do dia");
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
    }
    catch (AtendimentoJaAgendadoException ex)
    {
        Console.WriteLine($"\nAviso: {ex.Message}");
        return;
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"\nErro: {ex.Message}");
        return;
    }
    finally
    {
        Console.WriteLine(
            "\nOperação de agendamento finalizada.");
    }

    Console.WriteLine(
        "\nAgendamento realizado com sucesso!");

    Console.WriteLine(
        $"Serviço: {servico.Nome}");

    Console.WriteLine(
        $"Disponibilidade: {servico.DescreverDisponibilidade()}");

    OnItemProcessado(servico);
}

// Método para salvar os serviços em um arquivo JSON.
private void SalvarServicos()
{
    Console.WriteLine("\n===== SALVAR SERVIÇOS =====");

    try
    {
        PersistenciaServicos.Salvar(servicos, caminhoJson);

        Console.WriteLine(
            $"Quantidade salva: {servicos.Count}");

        Console.WriteLine(
            $"Arquivo: {Path.GetFullPath(caminhoJson)}");
    }
    catch (IOException ex)
    {
        Console.WriteLine(
            $"Erro ao gravar o arquivo: {ex.Message}");
    }
    catch (UnauthorizedAccessException ex)
    {
        Console.WriteLine(
            $"Acesso ao arquivo negado: {ex.Message}");
    }
    catch (JsonException ex)
    {
        Console.WriteLine(
            $"Erro na serialização: {ex.Message}");
    }
}

// Método para carregar os serviços de um arquivo JSON.
private void CarregarServicos()
{
    Console.WriteLine("\n===== CARREGAR SERVIÇOS =====");

    if (!File.Exists(caminhoJson))
    {
        Console.WriteLine("Arquivo JSON não encontrado.");
        return;
    }

    if (servicos.Count > 0)
    {
        Console.Write(
            "Substituir os serviços atuais? (S/N): ");

        string? resposta = Console.ReadLine();

        if (!string.Equals(
            resposta?.Trim(),
            "S",
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Carregamento cancelado.");
            return;
        }
    }

    try
    {
        List<Servico> recuperados =
            PersistenciaServicos.Carregar(caminhoJson);

        HashSet<string> codigos =
            new HashSet<string>();

        foreach (Servico servico in recuperados)
        {
            if (servico == null)
            {
                Console.WriteLine(
                    "O arquivo contém um serviço inválido.");
                return;
            }

            if (!ValidadorCodigoServico.TryValidarCodigo(
                servico.CodigoServico, out string codigo))
            {
                Console.WriteLine(
                    "O arquivo contém um código inválido.");
                return;
            }

            if (!codigos.Add(codigo))
            {
                Console.WriteLine(
                    $"Código duplicado no arquivo: {codigo}");
                return;
            }
        }

        servicos.Clear();

        servicos.AddRange(recuperados);

        Console.WriteLine(
            "Serviços carregados com sucesso!");

        Console.WriteLine(
            $"Quantidade recuperada: {servicos.Count}");
    }
    catch (IOException ex)
    {
        Console.WriteLine(
            $"Erro de leitura: {ex.Message}");
    }
    catch (UnauthorizedAccessException ex)
    {
        Console.WriteLine(
            $"Acesso ao arquivo negado: {ex.Message}");
    }
    catch (JsonException ex)
    {
        Console.WriteLine(
            $"Arquivo JSON inválido: {ex.Message}");
    }
}

// Método para consultar serviços por categoria e exibir os resultados.
private void ConsultarCategorias()
{
    Console.WriteLine("\n===== CONSULTA POR CATEGORIA =====");

    Dictionary<string, List<Servico>> grupos =
        CatalogoServicos.AgruparPorCategoria(servicos);

    CatalogoServicos.ExibirCategorias(grupos);
}

// Método para filtrar serviços por categoria informada pelo usuário.
private void FiltrarServicos()
{
    Console.WriteLine("\n===== FILTRAR SERVIÇOS =====");

    Console.Write("Informe a categoria: ");

    string? categoria = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(categoria))
    {
        Console.WriteLine("Categoria inválida!");
        return;
    }

    FiltroServicos.FiltrarEExibir(
        servicos, categoria.Trim());
}

   // Chamada para integrar o mapa de estações com a lista de serviços cadastrados.
        private void ConsultarMapaEstacoes()
        {
            MapaEstacoes.ExibirMapaIntegrado(servicos);
        }
    }
}

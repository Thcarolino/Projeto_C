using System;
using System.IO;
using System.Collections.Generic;

namespace PetShop.Resolucoes.Exe13
{
    public class RegistroAcoes
    {
        private const string caminhoLog =
            "AT/Resolucoes/Exe13/agendamentos.log";

        private readonly Dictionary<DateTime, int>
            acoesPorDia = new Dictionary<DateTime, int>();

        public void RegistrarLog(
            object? sender, ItemProcessadoEventArgs e)
        {
            string registro =
                $"[{e.Timestamp:dd/MM/yyyy HH:mm:ss}] " +
                $"AGENDAMENTO | " +
                $"Código: {e.Item.CodigoServico} | " +
                $"Serviço: {e.Item.Nome} | " +
                $"Categoria: {e.Item.Categoria}";

            try
            {
                File.AppendAllText(
                    caminhoLog,
                    registro + Environment.NewLine);

                Console.WriteLine(
                    "[LOG] Agendamento registrado no arquivo.");
            }
            catch (IOException ex)
            {
                Console.WriteLine(
                    $"[LOG] Erro ao gravar: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine(
                    $"[LOG] Acesso negado: {ex.Message}");
            }
        }

        public void ContabilizarAcao(
            object? sender, ItemProcessadoEventArgs e)
        {
            DateTime dia = e.Timestamp.Date;

            if (!acoesPorDia.ContainsKey(dia))
            {
                acoesPorDia[dia] = 0;
            }

            acoesPorDia[dia]++;

            Console.WriteLine(
                $"[CONTADOR] Agendamentos do dia: " +
                $"{acoesPorDia[dia]}");
        }

        public int ConsultarTotalHoje()
        {
            DateTime hoje = DateTime.Today;

            if (acoesPorDia.TryGetValue(
                hoje, out int quantidade))
            {
                return quantidade;
            }

            return 0;
        }
    }
}

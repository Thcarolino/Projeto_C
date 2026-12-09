using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using PetShop.Resolucoes.Exe06;

namespace PetShop.Resolucoes.Exe11
{
    public class PersistenciaServicos
    {
        public static void Salvar(
            List<Servico> servicos, string caminho)
        {
            JsonSerializerOptions opcoes =
                new JsonSerializerOptions
                {
                    WriteIndented = true
                };

            using (FileStream arquivo = File.Create(caminho))
            {
                JsonSerializer.Serialize(
                    arquivo, servicos, opcoes);
            }

            Console.WriteLine("Serviços salvos com sucesso!");
        }

        public static List<Servico> Carregar(string caminho)
        {
            if (!File.Exists(caminho))
            {
                Console.WriteLine("Arquivo não encontrado.");

                return new List<Servico>();
            }

            using (FileStream arquivo = File.OpenRead(caminho))
            {
                List<Servico>? servicos =
                    JsonSerializer.Deserialize<List<Servico>>(
                        arquivo);

                return servicos ?? new List<Servico>();
            }
        }
    }
}

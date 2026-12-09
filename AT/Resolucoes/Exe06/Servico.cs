using System;
using System.Text.Json.Serialization;
using PetShop.Resolucoes.Exe07;

namespace PetShop.Resolucoes.Exe06
{
[JsonPolymorphic(TypeDiscriminatorPropertyName = "TipoServico")]
[JsonDerivedType(typeof(ServicoEstetica), "Estetica")]
[JsonDerivedType(typeof(ServicoHospedagem), "Hospedagem")]
    public abstract class Servico : IAgendavel
    {
        // Campos privados
        private string nome;
        private string categoria;
        private int anoCriacao;
        private string codigoServico;

        // Propriedades públicas
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public string Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }

        public int AnoCriacao
        {
            get { return anoCriacao; }
            set
            {
                if (value <= DateTime.Now.Year)
                {
                    anoCriacao = value;
                }
            }
        }

        public string CodigoServico
        {
            get { return codigoServico; }
            set { codigoServico = value; }
        }

        // Construtor
        public Servico(string nome, string categoria,
            int anoCriacao, string codigoServico)
        {
            this.nome = nome;
            this.categoria = categoria;
            this.codigoServico = codigoServico;

            AnoCriacao = anoCriacao;
        }
        
        // Método abstrato para descrever a disponibilidade do serviço
        public abstract string DescreverDisponibilidade();

        // Método abstrato para verificar se o serviço pode ser agendado
        public abstract bool PodeAgendar();
        
        // Método abstrato para agendar o serviço
        public abstract void Agendar();

        // Sobrescrita do método ToString
        public override string ToString()
        {
            return $"Nome: {Nome}\n" +
                   $"Categoria: {Categoria}\n" +
                   $"Ano de criação: {AnoCriacao}\n" +
                   $"Código do serviço: {CodigoServico}";
        }
    }
}

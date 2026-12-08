using PetShop.Resolucoes.Exe06;

namespace PetShop.Resolucoes.Exe07
{
    public class ServicoEstetica : Servico
    {
        public string EstacaoAtendimento { get; set; }

        public bool EstacaoOcupada { get; set; }

        public ServicoEstetica(string nome, string categoria,
            int anoCriacao, string codigoServico,
            string estacaoAtendimento)
            : base(nome, categoria, anoCriacao, codigoServico)
        {
            EstacaoAtendimento = estacaoAtendimento;
            EstacaoOcupada = false;
        }

        public override bool PodeAgendar()
        {
            return !EstacaoOcupada;
        }

        public override string DescreverDisponibilidade()
        {
            if (PodeAgendar())
            {
                return $"Disponível - Estação: {EstacaoAtendimento}";
            }

            return $"Em Atendimento - Estação: {EstacaoAtendimento}";
        }
    }
}

namespace PetShop.Resolucoes.Exe11
{
    public record ResultadoDisponibilidade(
        string CodigoServico,
        string Nome,
        EstadoDisponibilidade Estado,
        string Descricao
    );
}

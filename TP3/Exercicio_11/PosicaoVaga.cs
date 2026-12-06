
namespace Estacionamento
{
    public struct PosicaoVaga
    {
        public int Andar;
        public int NumeroVaga;

        // Construtor:
        public PosicaoVaga(int andar, int numeroVaga)
        {
            Andar = andar;
            NumeroVaga = numeroVaga;
        }
    }
}

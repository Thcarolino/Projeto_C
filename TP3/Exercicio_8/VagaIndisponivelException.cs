
using System;

namespace Estacionamento
{
    public class VagaIndisponivelException : Exception
    {
        public VagaIndisponivelException(string mensagem)
            : base(mensagem)
        {
        }
    }
}

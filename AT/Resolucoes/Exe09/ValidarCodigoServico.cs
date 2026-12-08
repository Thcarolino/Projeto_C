namespace PetShop.Resolucoes.Exe09
{
    public class ValidadorCodigoServico
    {
        public static bool TryValidarCodigo(
            string? entrada, out string codigoValido)
        {
            codigoValido = string.Empty;

            if (string.IsNullOrWhiteSpace(entrada))
            {
                return false;
            }

            if (entrada.Length != 13)
            {
                return false;
            }

            foreach (char caractere in entrada)
            {
                if (caractere < '0' || caractere > '9')
                {
                    return false;
                }
            }

            codigoValido = entrada;

            return true;
        }
    }
}

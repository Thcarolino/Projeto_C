using System;

namespace PetShop.Resolucoes.Exe01
{
    public class AmbienteSistema
    {
        public static void Executar()
        {
            Console.WriteLine("====================================");
            Console.WriteLine(" Bem-vindo ao Sistema de Pet Shops!");
            Console.WriteLine("====================================");

            Console.WriteLine($"Sistema operacional: {Environment.OSVersion}");
            Console.WriteLine($"Versão do .NET: {Environment.Version}");
        }
    }
}

using System;
using PetShop.Resolucoes.Exe01;
using PetShop.Resolucoes.Exe02;
using PetShop.Resolucoes.Exe03;
using PetShop.Resolucoes.Exe04;
using PetShop.Resolucoes.Exe05;
using PetShop.Resolucoes.Exe06;
using PetShop.Resolucoes.Exe07;
using PetShop.Resolucoes.Exe08;
using PetShop.Resolucoes.Exe09;
using PetShop.Resolucoes.Exe10;
using PetShop.Resolucoes.Exe11;
using PetShop.Resolucoes.Exe12;
using PetShop.Resolucoes.Exe13;
public class Program
{
    public static void Main(string[] args)
    {
        //Exe01();
        //Exe02();
        //Exe03();
        //Exe04();
        //Exe05();
        //Exe06();
        //Exe07();
        //Exe08();
        //Exe09();
        //Exe10();
        //Exe11();
        //Exe12();
        Exe13();
    }

    public static void Exe01()
    {
        AmbienteSistema.Executar();
    }

    public static void Exe02()
    {
        CalculoDias.Executar();
    }

    public static void Exe03()
    {
        CalculadoraPenalidade.Executar();
    }

    public static void Exe04()
    {
        LeituraServicos.Executar();
    }

    public static void Exe05()
    {
        LeituraServicosRefatorada.Executar();
    }

    public static void Exe06()
    {
       TesteServico.Executar();
    }

    public static void Exe07()
    {
        TesteSubtipos.Executar();
    }

    public static void Exe08()
    {
        TestePolimorfismo.Executar();
    }

    public static void Exe09()
    {
        TesteTratamentoErros.Executar();
    }

    public static void Exe10()
    {
        TesteMapaEstacoes.Executar();
    }

    public static void Exe11()
    {
        TesteColecoes.Executar();
    }

    public static void Exe12()
    {
        TesteRefatoracao.Executar();
    }

    public static void Exe13()
    {
        SistemaPetShop.Executar();
    }
}
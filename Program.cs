
using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
namespace treino001;

class Program
{

    private static double saldoDestino = 500;
    private static ContaBancaria conta1 = new ContaBancaria("Jeferson");
    private static ContaBancaria conta2 = new ContaBancaria("Karina");

    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("pt-BR");
        Menu();
    }
    static void Menu()
    {
        bool executando = true;

        while (executando)
        {

            Console.Clear();
            Console.WriteLine("Bem-vindo ao banco, o que deseja fazer?:");
            Console.WriteLine("1 - Consultar saldo");
            Console.WriteLine("2 - Sacar dinheiro");
            Console.WriteLine("3 - Depositar dinheiro");
            Console.WriteLine("4 - Histórico");
            Console.WriteLine("5 - Transferência");
            Console.WriteLine("6 - Sair");

            int.TryParse(Console.ReadLine(), out int opcao);

            switch (opcao)
            {
                case 1: Consultar(); break;
                case 2: Sacar(); break;
                case 3: Depositar(); break;
                case 4: Historico(); break;
                case 5: Transferir(); break;
                case 6: executando = false; break;
                default: Console.WriteLine("Opção invalida"); Console.ReadKey(); break;
            }
        }
    }
    static void Consultar()
    {
        var saldo = conta1.Consultar();
        Console.WriteLine($"Seu saldo é {saldo:C2}");
        Console.ReadKey();

        var saldo2 = conta2.Consultar();
        Console.WriteLine($"Seu saldo é {saldo2:C2}");
        Console.ReadKey();
    }
    static void Sacar()
    {
        Console.WriteLine("Digite o valor");
        if (!decimal.TryParse(Console.ReadLine(), out decimal valor))
        {
            Console.WriteLine("Valor invalido");
            Console.ReadKey();
            return;
        }

        if (valor <= 0)
        {
            Console.WriteLine("Não é possivel sacar valor zero ou negativo");
            Console.ReadKey();
        }
        else
        {
            bool resultado = conta1.Sacar(valor);


            if (resultado == false)
            {
                Console.WriteLine("O saldo é insuficiente");
                Console.ReadKey();

            }
            else
            {
                Console.WriteLine($"Você Sacou {valor:C2}");
                Console.ReadKey();
            }
        }
    }
    static void Depositar()
    {
        Console.WriteLine("Digite o valor");
        if(!decimal.TryParse(Console.ReadLine(), out decimal valor))
        {
            Console.WriteLine("Valor invalido");
            Console.ReadKey();
            return;
        }
     
        bool resultado = conta1.Depositar(valor);
        if (resultado == false)
        {
            Console.WriteLine("Não é possivel depositor valor negativo ou nulo");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine($" Você depositou {valor:C2} ");
            Console.ReadKey();
        }
    }
    static void Historico()
    {
        var historico = conta1.ObterHistorico();
        if(historico.Count == 0)
        {
            Console.WriteLine("Não foram feitas transações até o momento");
            Console.ReadKey();
            return;
        }

        foreach (var item in historico)
        {
            Console.WriteLine(item);
        }
        Console.ReadKey();

    }
    static void Transferir()
    {
        Console.WriteLine("Digite o valor de transferência:");
        if(!decimal.TryParse(Console.ReadLine(), out decimal valor))
        {
            Console.WriteLine("Valor invalido");
            Console.ReadKey();
            return;
        }
       
        bool transferencia = conta1.Transferir(conta2, valor);
        if (transferencia == false)
        {
            Console.WriteLine("A transferência não foi realizada");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine($"a transferência de {valor:C2} foi realizada");
            conta1.RegistrarTransacao($"{conta1.Nome} transferiu o valor {valor:C2} para a conta {conta2.Nome}");
            conta2.RegistrarTransacao($"{conta1.Nome} transferiu {valor:C2} para a sua conta");
            Console.ReadKey();
        }

    }
}




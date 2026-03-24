using System;
using System.Globalization;

namespace Bank
{
    class Program
    {
        static void Main(string[] args)
        {
            Conta conta1;

            Console.Write("Número da conta: ");
            string numeroConta = Console.ReadLine();

            Console.Write("Nome do titular: ");
            string nomeTitular = Console.ReadLine();

            Console.Write("Haverá depósito inicial(s/n)? ");
            char resposta = char.Parse(Console.ReadLine());

            if (resposta == 's' || resposta == 'S')
            {
                Console.Write("Informe o valor de depósito inicial: ");
                double depositoInicial = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                conta1 = new Conta(numeroConta, nomeTitular, depositoInicial);

            }

            else
            {
                conta1 = new Conta(numeroConta, nomeTitular);
            }

            Console.WriteLine("Dados da conta: ");
            Console.WriteLine(conta1);

            Console.WriteLine("Informe um valor para depósito: ");
            double valorDeposito = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            conta1.FazerDeposito(valorDeposito);

            Console.WriteLine("Dados atualizados: ");
            Console.WriteLine(conta1);

            Console.WriteLine("Informe um valor para saque: ");
            double valorSaque = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            conta1.FazerSaque(valorSaque);

            Console.WriteLine("Dados atualizados: ");
            Console.WriteLine(conta1);

            Console.ReadLine();
        }
    }
}
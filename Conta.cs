using System;
using System.Globalization;

namespace Bank
{
    class Conta
    {
        public string NumeroConta {  get; private set; }
        public string NomeTitular {  get; set; }
        public double Saldo { get; private set; }

        public Conta(string numeroConta, string nomeTitular) // Sem depósito
        {
            if (string.IsNullOrEmpty(numeroConta) || numeroConta.Length < 6)
            {
                throw new ArgumentException("O número da conta deve ter no mínimo 6 dígitos.");
            }

            NumeroConta = numeroConta;
            NomeTitular = nomeTitular;
            Saldo = 0.0;
        }

        public Conta(string numeroConta, string nomeTitular, double depositoInicial) : this(numeroConta, nomeTitular) // Com depósito
        {
            FazerDeposito(depositoInicial);
        }

        public void FazerDeposito(double valor)
        {
            if (valor <= 0.0)
            {
                throw new ArgumentException("Valor inválido.");
            }
            else
            {
                Saldo += valor;
            }
        }

        public void FazerSaque(double valor)
        {
            if (valor <= 0.0)
            {
                throw new ArgumentException("Valor inválido.");
            }
            else
            {
                double taxa = 5.0;
                Saldo -= valor + taxa;
            }

        }

        public override string ToString()
        {
            return "Conta: "
            + NumeroConta
            + " | Titular da conta: "
            + NomeTitular
            + " | Saldo atual: "
            + Saldo.ToString("F2", CultureInfo.InvariantCulture);
        }


    }
}

   



  
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
using System.Globalization;
using System.Transactions;

namespace Encapsulamento__Construtores_
{
    class Conta_Bancaria
    {
        public int Numero { get; private set; }
        public string Titular { get; set; }
        public double Saldo { get; private set; }

        public Conta_Bancaria(int numero, string titular)
        {
            Numero = numero;
            Titular = titular;
        }

        public Conta_Bancaria(int numero, string titular, double depositoInicial) : this(numero, titular)
        {
            Deposito(depositoInicial);
        }

        public void Deposito(double quantia)
        {
            Saldo += quantia;
        }

        public void Saque(double quantia)
        {
            Saldo -= quantia + 5;
        }
        public override string ToString()
        {
            return "Conta: " + Numero + Environment.NewLine 
                + "Titular: " + Titular + Environment.NewLine 
                + "Saldo: R$" 
                + Saldo.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
    }

using Encapsulamento__Construtores_;
using System.ComponentModel;
using System.Globalization;

namespace Course
{
    class Program
    {
        static void Main(string[] args)
        {

            Conta_Bancaria c;


            Console.Write("Entre com o número da conta: ");
            int numero = int.Parse(Console.ReadLine());
            Console.Write("Entre o titular da conta: ");
            string titular = Console.ReadLine();
            Console.Write("Haverá depósito inicial (s/n)? ");
            char resposta = char.Parse(Console.ReadLine());
            
            if (resposta == 's' || resposta == 'S')
            {
                Console.Write("Entre com o valor de depósito inicial: ");
                double depositoInicial = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                c = new Conta_Bancaria(numero, titular, depositoInicial);
            }
            else
            {
                c = new Conta_Bancaria(numero, titular);
            }

            Console.WriteLine();
            Console.WriteLine("Dados da conta: ");
            Console.WriteLine(c);

            Console.WriteLine();
            Console.Write("Entre com um valor para depósito: ");
            double quantia = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            c.Deposito(quantia);
            Console.WriteLine();
            Console.WriteLine("Dados Atualizados:");
            Console.WriteLine(c);

            Console.WriteLine();
            Console.Write("Entre com um valor para saque: ");
            quantia = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            c.Saque(quantia);
            Console.WriteLine();
            Console.WriteLine("Dados Atualizados:");
            Console.WriteLine(c);
        }
    }
}


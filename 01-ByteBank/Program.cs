using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_ByteBank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ContaCorrente contaDoDiego = new ContaCorrente();

            contaDoDiego.titular = "Diego";
            contaDoDiego.agencia = 863;
            contaDoDiego.numero = 1232;
            contaDoDiego.saldo = 100;

            Console.WriteLine("Titular: " + contaDoDiego.titular);

            Console.WriteLine("Agencia: " + contaDoDiego.agencia);


            Console.ReadLine();

        }
    }
}

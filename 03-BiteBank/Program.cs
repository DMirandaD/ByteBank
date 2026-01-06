using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_ByteBank
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ContaCorrente contaDiego = new ContaCorrente();

            contaDiego.titular = "Diego";
            contaDiego.agencia = 1;
            contaDiego.numero = 12345;

            if (contaDiego.saldo >= 100)
            {

            }


            Console.ReadLine();
        }
    }
}

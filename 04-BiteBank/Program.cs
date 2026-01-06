using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_BiteBank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ContaCorrente contaDaManu = new ContaCorrente();

            contaDaManu.titular = "Manu";

            Console.WriteLine(contaDaManu.saldo);

            bool resultadoSaque = contaDaManu.Sacar(500);
           
            Console.WriteLine(contaDaManu.saldo);

            Console.WriteLine(resultadoSaque);

            contaDaManu.Depositar(500);

            Console.WriteLine(contaDaManu.saldo);


            ContaCorrente contaDoDiego = new ContaCorrente();

            contaDoDiego.titular = "Diego";

            Console.WriteLine("Saldo da Manu: " + contaDaManu.saldo);
            Console.WriteLine("Saldo Diego: " + contaDoDiego.saldo);
           




            contaDaManu.Transferir (200,contaDoDiego);

            Console.WriteLine("Depois da transferencia de R$ 200,00 Saldos atualizados:");

            Console.WriteLine("Saldo da Manu: " + contaDaManu.saldo);
            Console.WriteLine("Saldo Diego: " + contaDoDiego.saldo);
            






            Console.ReadLine();

        }
    }
}

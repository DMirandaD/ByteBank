using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_ByteBank
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            //Cliente diego = new Cliente();
            //diego.nome = "Diego";
            //diego.profissao = "Desenvolvedor C#";
            //diego.cpf = "123.456.789.12";

            ContaCorrente conta = new ContaCorrente();

            //conta.titular = diego;

            conta.titular = new Cliente();
            conta.titular.nome = "Diego";
            conta.titular.cpf = "123.456.789.12";
            conta.titular.profissao = "Desenvolvedor C#";

            conta.saldo = 500;
            conta.agencia = 563;
            conta.numero = 555555;


            //Console.WriteLine(diego.nome);

            Console.WriteLine(conta.titular.nome);


            Console.ReadLine();

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteTecnico
{
    public class Fibonacci
    {
        public static void DesafioFibonacci()
        {
            try
            {
                Console.Write("Digite um número inteiro: ");
                int x = int.Parse(Console.ReadLine());
                int primeiroElemento = 0;
                int segundoElemento = 1;
                    
                int proximo;
                
                Console.Write("Sequência de Fibonacci: ");
                for (int i = 0; i < x; i++)
                {
                    if (i == x - 1)
                    {
                        Console.Write(primeiroElemento);
                    }
                    else
                    {
                        Console.Write(primeiroElemento + ", ");
                    }

                    proximo = primeiroElemento + segundoElemento;
                    //Primeiro vira o segundo elemento:
                    primeiroElemento = segundoElemento;
                    //Segundo vira a soma dos dois elementos anteriores:
                    segundoElemento = proximo;
                }
                Console.WriteLine();
            }
            catch (Exception e) {
                Console.WriteLine("Erro: " + e.Message);
            }
        }
    }
}

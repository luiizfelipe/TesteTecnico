using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteTecnico
{
    public class Palindromo
    {
        public static void DesafioPalindromo()
        {
            Console.Write("Digite uma palavra: ");
            string palavra = Console.ReadLine();
            palavra = palavra.Replace(" ", "").Trim();
            string palavraReversa = string.Empty;

            for (int i = palavra.Length - 1; i >= 0; i--)
            {
                palavraReversa += palavra[i];
            }

            if (palavra.ToLower() == palavraReversa.ToLower())
            {
                Console.WriteLine("A palavra é um palíndromo.");
            }
            else
            {
                Console.WriteLine("A palavra não é um palíndromo.");
            }
        }
    }
}

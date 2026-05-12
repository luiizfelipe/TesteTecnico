using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteTecnico
{
    public class Gritado
    {

        public static void DesafioGritado()
        {
            try
            {
                Console.Write("Digite uma frase: ");
                string fraseGritada = Console.ReadLine().Trim();
                string fraseFiltrada = "";
                for (int i = 0; i < fraseGritada.Length; i++) {
                    if (i == fraseGritada.Length - 1) {
                        fraseFiltrada += fraseGritada[i];
                        break;
                    }

                    char atual = fraseGritada[i];

                    if((atual == '!' || atual == '?') && atual == fraseGritada[i+1]) {
                        continue;
                    } else
                    {
                        fraseFiltrada += fraseGritada[i];
                    }

                }
                Console.WriteLine("Frase filtrada: " + fraseFiltrada);
            }
            catch (Exception e)
            {
                Console.WriteLine("Erro: " + e.Message);
            }
        }
    }
}

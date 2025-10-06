using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZAStartExercicios
{
    public static class ExercicioUmParOuImpar
    {
        public static void Executar()
        {
            // Receber um número e imprimir se ele é par ou ímpar.

            Console.WriteLine("Digite um número:");
            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out int numero))
            {
                Console.WriteLine("Entrada inválida. Por favor, digite um número inteiro.");
                return;
            }

            if (numero % 2 == 0)
            {
                Console.WriteLine("O número é par.");
            }
            else
            {
                Console.WriteLine("O número é ímpar.");
            }
        }
    }
}

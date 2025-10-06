using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZAStartExercicios
{
    public static class ExericioSeteFibonacciRecursivo
    {
        public static void Executar() 
        {
            Console.WriteLine("Digite um número para calcular a sequência de Fibonacci:");

            int quantidade = int.Parse(Console.ReadLine());

            Console.WriteLine($"Sequência de Fibonacci até {quantidade}:");
            for (int i = 0; i < quantidade; i++)
            {
                Console.Write($"{Fibonacci(i)} ");
            }

            static int Fibonacci(int numero)
            {
                if (numero == 0)
                    return 0;
                if (numero == 1)
                    return 1;

                return Fibonacci(numero - 1) + Fibonacci(numero - 2);
            }
        }
    }
}

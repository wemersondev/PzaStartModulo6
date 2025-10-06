namespace PZAStartExercicios
{
    public static class ExercicioSeteFibonacci
    {
        public static void Executar() 
        {
            Console.WriteLine("=== SEQUÊNCIA FIBONACCI ===");
            Console.WriteLine("Quantos números da sequência Fibonacci você deseja gerar?");
            int quantidade = int.Parse(Console.ReadLine());

            Console.WriteLine("\nSequência Fibonacci: ");

            int a = 0;
            int b = 1;

            for (int i = 0; i < quantidade; i++)
            {
                Console.Write($"{a}");
                int proximo = a + b;
                a = b;
                b = proximo;
            }
        }
    }
}

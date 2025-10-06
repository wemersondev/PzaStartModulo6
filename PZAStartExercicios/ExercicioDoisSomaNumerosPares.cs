namespace PZAStartExercicios
{
    public static class ExercicioDoisSomaNumerosPares
    {
        public static void Executar()
        {
            //Recebe um número e soma os números pares até esse número.

            Console.WriteLine("Digite um número inteiro positivo:");
            string? entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out int numero) || numero < 0)
            {
                Console.WriteLine("Entrada inválida. Por favor, digite um número inteiro positivo.");
                return;
            }

            int somaPares = 0;

            for (int i = 0; i <= numero; i += 2)
            {
                somaPares += i;
            }

            Console.WriteLine($"A soma dos números pares até {numero} é: {somaPares}");
        }
    }
}

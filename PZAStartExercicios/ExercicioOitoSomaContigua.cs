namespace PZAStartExercicios
{
    public static class ExercicioOitoSomaContigua
    {
        public static void Executar()
        {
            Console.WriteLine("Digite uma sequência de números separados por espaço:");
            string? entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("Nenhum número informado!");
                return;
            }

            int[] numeros = entrada.Split(' ')
                                   .Select(int.Parse)
                                   .ToArray();

            int somaAtual = 0;
            int maiorSoma = int.MinValue;

            for (int i = 0; i < numeros.Length; i++)
            {
                somaAtual += numeros[i];
                if (somaAtual > maiorSoma)
                {
                    maiorSoma = somaAtual;
                }
                if (somaAtual < 0)
                {
                    somaAtual = 0;
                }
            }

            Console.WriteLine($"A maior soma contígua é: {maiorSoma}");

        }
    }
}

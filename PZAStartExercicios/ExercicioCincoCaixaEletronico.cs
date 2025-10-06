namespace PZAStartExercicios
{
    public static class ExercicioCincoCaixaEletronico
    {
        public static decimal saldo = 0;
        public static void Executar()
        {

            while (true)
            {
                Console.WriteLine("\n=== CAIXA ELETRÔNICO ===");
                Console.WriteLine("1 - Consultar saldo");
                Console.WriteLine("2 - Depositar");
                Console.WriteLine("3 - Sacar");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                string? opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1":
                        ConsultarSaldo(saldo);
                        break;
                    case "2":
                        saldo = Depositar(saldo);
                        break;
                    case "3":
                        saldo = Sacar(saldo);
                        break;
                    case "0":
                        Console.WriteLine("Encerrando o sistema... até logo!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida! Tente novamente.");
                        break;
                }
            }
        }



        public static decimal Sacar(decimal valor)
        {
            Console.WriteLine("Digite o valor a ser sacado: ");
            if (!decimal.TryParse(Console.ReadLine(), out valor) || valor <= 0)
            {
                Console.WriteLine("Valor inválido. Tente novamente.");
                return saldo;
            }

            if (saldo <= 0)
            {
                Console.WriteLine("Saldo insuficiente para saque.");
                return saldo;
            }

            if (valor > saldo)
            {
                Console.WriteLine("Saldo insuficiente para saque.");
                return saldo;
            }

            saldo -= valor;
            return saldo;
        }

        public static decimal Depositar(decimal valor)
        {
            Console.WriteLine("Digite o valor a ser depositado: ");
            if (!decimal.TryParse(Console.ReadLine(), out valor) || valor <= 0)
            {
                Console.WriteLine("Valor inválido. Tente novamente.");
                return saldo;
            }

            saldo += valor;
            return saldo;
        }

        public static void ConsultarSaldo(decimal saldo)
        {
            Console.WriteLine($"Seu saldo atual é: R$ {saldo:F2}");
        }
    }
}

namespace PZAStartExercicios
{
    public static class ExercicioSeisControleEstoque
    {
        public static List<Produto> produtos = new List<Produto>();
        public static int contador = 1;
        public static bool executando = true;

        public static void Executar()
        {
            while (executando)
            {
                Console.WriteLine("\n=== SISTEMA DE ESTOQUE ===");
                Console.WriteLine("1 - Cadastrar Produto");
                Console.WriteLine("2 - Listar Produtos");
                Console.WriteLine("3 - Atualizar Produto");
                Console.WriteLine("4 - Excluir Produto");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                string? opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1":
                        CadastrarProduto(produtos, ref contador);
                        break;
                    case "2":
                        ListarProdutos(produtos);
                        break;
                    case "3":
                        AtualizarProduto(produtos);
                        break;
                    case "4":
                        ExcluirProduto(produtos);
                        break;
                    case "0":
                        executando = false;
                        Console.WriteLine("Encerrando o sistema... até a próxima!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }


        }

        public static void ExcluirProduto(List<Produto> produtos)
        {
            Console.Write("Digite o ID do produto a excluir: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Produto? produto = produtos.FirstOrDefault(p => p.Id == id);
                if (produto != null)
                {
                    produtos.Remove(produto);
                    Console.WriteLine("Produto excluído com sucesso!");
                }
                else
                {
                    Console.WriteLine("Produto não encontrado!");
                }
            }
        }

        public static void AtualizarProduto(List<Produto> produtos)
        {
            Console.Write("Digite o ID do produto a atualizar: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Produto? produto = produtos.FirstOrDefault(p => p.Id == id);
                if (produto != null)
                {
                    Console.Write("Novo preço: ");
                    decimal novoPreco = decimal.Parse(Console.ReadLine()!);

                    Console.Write("Nova quantidade: ");
                    int novaQtd = int.Parse(Console.ReadLine()!);

                    produto.AtualizarPreco(novoPreco);
                    produto.AtualizarQuantidade(novaQtd);

                    Console.WriteLine("Produto atualizado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Produto não encontrado!");
                }
            }
        }

        public static void ListarProdutos(List<Produto> produtos)
        {
            if (produtos.Count == 0)
                Console.WriteLine("Nenhum produto cadastrado.");
            else
            {
                Console.WriteLine("=== LISTA DE PRODUTOS ===");
                foreach (var produto in produtos)
                    Console.WriteLine(produto);
            }
        }

        public static void CadastrarProduto(List<Produto> produtos, ref int contador)
        {
            Console.Write("Digite o nome do produto: ");
            string? nome = Console.ReadLine();

            Console.Write("Digite o preço: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal preco) || preco <= 0)
            {
                Console.WriteLine("Preço inválido!");
                return;
            }

            Console.Write("Digite a quantidade: ");
            if (!int.TryParse(Console.ReadLine(), out int quantidade) || quantidade < 0)
            {
                Console.WriteLine("Quantidade inválida!");
                return;
            }

            Produto novo = new Produto(contador++, nome, preco, quantidade);
            produtos.Add(novo);
            Console.WriteLine("Produto cadastrado com sucesso!");
        }
    }
}

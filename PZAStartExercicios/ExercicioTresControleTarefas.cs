namespace PZAStartExercicios
{
    public static class ExercicioTresControleTarefas
    {
        public static void Executar() 
        {
            //Criar um controle de tarefas, que permita listar, adicionar e marcar tarefas como concluídas.

            List<Tarefa> tarefas = new List<Tarefa>();

            while (true)
            {
                Console.WriteLine("\n=== CONTROLE DE TAREFAS ===");
                Console.WriteLine("1 - Adicionar Tarefa");
                Console.WriteLine("2 - Listar Tarefas");
                Console.WriteLine("3 - Marcar Tarefa como Concluída");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                string? entrada = Console.ReadLine();
                Console.WriteLine();

                if (!int.TryParse(entrada, out int opcao) || opcao > 3)
                {
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
                }

                if (opcao == 0)
                {
                    Console.WriteLine("Saindo...");
                    break;
                }

                if (opcao == 1)
                {
                    Console.Write("Descrição da tarefa: ");
                    string? descricao = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(descricao))
                    {
                        Console.WriteLine("Descrição inválida. Tente novamente.");
                        continue;
                    }

                    Tarefa novaTarefa = new Tarefa
                    {
                        Id = tarefas.Count + 1,
                        Descricao = descricao,
                        Concluida = false
                    };

                    tarefas.Add(novaTarefa);
                }

                if (opcao == 2)
                {
                    if (tarefas.Count == 0)
                    {
                        Console.WriteLine("Nenhuma tarefa cadastrada.");
                        continue;
                    }

                    Console.WriteLine("Lista de tarefas:");
                    foreach (var tarefa in tarefas)
                    {
                        Console.WriteLine(tarefa);
                    }
                }

                if (opcao == 3)
                {
                    Console.WriteLine("Digite o ID da tarefa a ser marcada como concluída: ");
                    string idEntrada = Console.ReadLine();
                    if (!int.TryParse(idEntrada, out int id) || id <= 0)
                    {
                        Console.WriteLine("ID inválido. Tente novamente.");
                        break;
                    }

                    var tarefa = tarefas.FirstOrDefault(t => t.Id == id);
                    if (tarefa == null)
                    {
                        Console.WriteLine("Tarefa não encontrada.");
                        continue;
                    }
                    tarefa.MarcarComoConcluida();
                    Console.WriteLine("Tarefa marcada como concluída.");
                }
            }
        }
    }
}

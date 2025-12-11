using System;
using System.Collections.Generic;

class Sistema
{
    static void Main()
    {
        Stack<string> pilhaEventos = new Stack<string>();
        Queue<string> filaTarefas = new Queue<string>();

        while (true)
        {
            Console.WriteLine("\n1. Registrar Evento");
            Console.WriteLine("2. Desfazer Último Evento");
            Console.WriteLine("3. Adicionar Tarefa à Fila");
            Console.WriteLine("4. Executar Próxima Tarefa");
            Console.Write("Opção: ");

            string escolha = Console.ReadLine();

            switch (escolha)
            {
                case "1":
                    Console.Write("Descrição do evento: ");
                    string evento = Console.ReadLine();
                    pilhaEventos.Push(evento);
                    Console.WriteLine("Evento armazenado.");
                    break;

                case "2":
                    if (pilhaEventos.Count > 0)
                    {
                        string removido = pilhaEventos.Pop();
                        Console.WriteLine($"Evento desfeito: {removido}");
                    }
                    else
                    {
                        Console.WriteLine("Nenhum evento para desfazer.");
                    }
                    break;

                case "3":
                    Console.Write("Digite a tarefa: ");
                    string tarefa = Console.ReadLine();
                    filaTarefas.Enqueue(tarefa);
                    Console.WriteLine("Tarefa adicionada à fila.");
                    break;

                case "4":
                    if (filaTarefas.Count > 0)
                    {
                        string exec = filaTarefas.Dequeue();
                        Console.WriteLine($"Executando tarefa: {exec}");
                    }
                    else
                    {
                        Console.WriteLine("Nenhuma tarefa na fila.");
                    }
                    break;
            }
        }
    }
}

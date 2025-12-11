using System;
using System.Collections.Generic;

class Processo
{
    public string Nome { get; set; }
    public int Prioridade { get; set; }

    public Processo(string nome, int prioridade)
    {
        Nome = nome;
        Prioridade = prioridade;
    }
}

class FilaPrioridade
{
    private List<Processo> processos = new List<Processo>();

    public void Adicionar(Processo p)
    {
        processos.Add(p);
        processos.Sort((a, b) => b.Prioridade.CompareTo(a.Prioridade));
    }

    public Processo Remover()
    {
        if (processos.Count == 0)
            return null;

        Processo p = processos[0];
        processos.RemoveAt(0);
        return p;
    }

    public bool Vazia()
    {
        return processos.Count == 0;
    }

    public void Exibir()
    {
        Console.WriteLine("\nFila de Prioridade:");
        foreach (var p in processos)
            Console.WriteLine($"{p.Nome} (Prioridade {p.Prioridade})");
    }
}

class Program
{
    static void Main()
    {
        FilaPrioridade fila = new FilaPrioridade();
        Stack<Processo> historico = new Stack<Processo>();

        fila.Adicionar(new Processo("Atualizar Sistema", 5));
        fila.Adicionar(new Processo("Chrome", 2));
        fila.Adicionar(new Processo("Antivirus", 4));
        fila.Adicionar(new Processo("Spotify", 1));
        fila.Adicionar(new Processo("Gerenciador de Arquivos", 3));

        fila.Exibir();

        Console.WriteLine("\nSimulando CPU:\n");

        while (!fila.Vazia())
        {
            Processo p = fila.Remover();
            Console.WriteLine($"Executando: {p.Nome} (Prioridade {p.Prioridade})");
            historico.Push(p);
        }

        Console.WriteLine("\nHistórico de Execução (Pilha):");
        while (historico.Count > 0)
        {
            var p = historico.Pop();
            Console.WriteLine($"{p.Nome}");
        }
    }
}

using System;

public class No
{
    public int Dado;
    public No Esquerdo;
    public No Direito;

    public No(int dado)
    {
        Dado = dado;
        Esquerdo = null;
        Direito = null;
    }
}

public class ArvoreBusca
{
    public No Topo;

    public void Adicionar(int dado)
    {
        Topo = InserirNodo(Topo, dado);
    }

    private No InserirNodo(No atual, int dado)
    {
        if (atual == null) return new No(dado);

        if (dado < atual.Dado)
            atual.Esquerdo = InserirNodo(atual.Esquerdo, dado);
        else if (dado > atual.Dado)
            atual.Direito = InserirNodo(atual.Direito, dado);

        return atual;
    }

    public void ExibirOrdenado(No atual)
    {
        if (atual != null)
        {
            ExibirOrdenado(atual.Esquerdo);
            Console.Write(atual.Dado + " ");
            ExibirOrdenado(atual.Direito);
        }
    }
}

class App
{
    static void Main()
    {
        ArvoreBusca estrutura = new ArvoreBusca();

        int[] valores = { 32, 15, 4, 78, 21, 56, 19, 8, 63 };
        Console.WriteLine("Adicionando valores: " + string.Join(", ", valores));

        foreach (int v in valores)
            estrutura.Adicionar(v);

        Console.Write("Resultado Em-Ordem: ");
        estrutura.ExibirOrdenado(estrutura.Topo);
        Console.WriteLine();
    }
}

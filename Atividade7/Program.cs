using System;
using System.Collections.Generic;

class TabelaHash
{
    private List<string>[] tabela = new List<string>[5];

    public TabelaHash()
    {
        for (int x = 0; x < tabela.Length; x++)
            tabela[x] = new List<string>();
    }

    private int FuncaoHash(string chave)
    {
        return chave.Length % 5;
    }

    public void Inserir(string texto)
    {
        int pos = FuncaoHash(texto);
        tabela[pos].Add(texto);
        Console.WriteLine($"Palavra '{texto}' adicionada no índice {pos}.");
    }

    public void Mostrar()
    {
        Console.WriteLine("\n--- Estrutura da Tabela Hash ---");
        for (int p = 0; p < tabela.Length; p++)
        {
            Console.Write($"Posição {p}: ");
            foreach (var elemento in tabela[p])
            {
                Console.Write($"[{elemento}] -> ");
            }
            Console.WriteLine("null");
        }
    }
}

class Program
{
    static void Main()
    {
        TabelaHash mapa = new TabelaHash();
        mapa.Inserir("Casa");
        mapa.Inserir("Moto");
        mapa.Inserir("Peixe");
        mapa.Inserir("Sol");
        mapa.Mostrar();
    }
}

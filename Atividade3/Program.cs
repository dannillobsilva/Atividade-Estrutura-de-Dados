using System;

public class No
{
    public string Faixa;
    public No Prox;
    public No Ant;

    public No(string faixa)
    {
        Faixa = faixa;
        Prox = null;
        Ant = null;
    }
}

public class ListaReproducao
{
    private No primeiro;
    private No ultimo;

    public void InserirFaixa(string titulo)
    {
        No novoItem = new No(titulo);

        if (primeiro == null)
        {
            primeiro = novoItem;
            ultimo = novoItem;
        }
        else
        {
            ultimo.Prox = novoItem;
            novoItem.Ant = ultimo;
            ultimo = novoItem;
        }

        Console.WriteLine($"Faixa '{titulo}' incluída.");
    }

    public void Reproduzir()
    {
        Console.WriteLine("\n--- Iniciando Reprodução ---");
        No atual = primeiro;

        while (atual != null)
        {
            Console.WriteLine($"Reproduzindo: {atual.Faixa}");
            atual = atual.Prox;
        }

        Console.WriteLine("Todas as faixas foram reproduzidas.\n");
    }
}

class App
{
    static void Main()
    {
        ListaReproducao minhasFaixas = new ListaReproducao();
        minhasFaixas.InserirFaixa("Nothing Else Matters");
        minhasFaixas.InserirFaixa("Sweet Child O' Mine");
        minhasFaixas.InserirFaixa("Back in Black");
        minhasFaixas.Reproduzir();
    }
}

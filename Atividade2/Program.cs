using System;

class Ordenacoes
{
    static void Main()
    {
        int[] valoresBrutos = { 15, 42, 9, 63, 28, 7, 91, 33, 18, 55 };
        Console.WriteLine("Lista Inicial: " + string.Join(", ", valoresBrutos));
        Console.WriteLine("--------------------------------------------------");

        int[] copiaBolha = (int[])valoresBrutos.Clone();
        OrdenarBolha(copiaBolha);
        Console.WriteLine("Resultado Bolha:     " + string.Join(", ", copiaBolha));

        int[] copiaSelecao = (int[])valoresBrutos.Clone();
        OrdenarSelecao(copiaSelecao);
        Console.WriteLine("Resultado Selecao:   " + string.Join(", ", copiaSelecao));

        int[] copiaInsercao = (int[])valoresBrutos.Clone();
        OrdenarInsercao(copiaInsercao);
        Console.WriteLine("Resultado Insercao:  " + string.Join(", ", copiaInsercao));
    }

    static void OrdenarBolha(int[] vetor)
    {
        int aux;
        for (int fim = vetor.Length - 1; fim >= 1; fim--)
        {
            for (int pos = 0; pos <= fim - 1; pos++)
            {
                if (vetor[pos] > vetor[pos + 1])
                {
                    aux = vetor[pos];
                    vetor[pos] = vetor[pos + 1];
                    vetor[pos + 1] = aux;
                }
            }
        }
    }

    static void OrdenarSelecao(int[] vetor)
    {
        int menor, aux;
        for (int i = 0; i < vetor.Length; i++)
        {
            menor = i;
            for (int j = i + 1; j < vetor.Length; j++)
            {
                if (vetor[j] < vetor[menor])
                {
                    menor = j;
                }
            }
            aux = vetor[i];
            vetor[i] = vetor[menor];
            vetor[menor] = aux;
        }
    }

    static void OrdenarInsercao(int[] vetor)
    {
        int j, aux;
        for (int i = 1; i < vetor.Length; i++)
        {
            aux = vetor[i];
            j = i;
            while (j > 0 && vetor[j - 1] >= aux)
            {
                vetor[j] = vetor[j - 1];
                j -= 1;
            }
            vetor[j] = aux;
        }
    }
}

using System;
using System.IO;

class NavegadorArquivos
{
    static void Main()
    {
        Console.WriteLine("Informe o diretório inicial (ex: C:\\Users ou . para o atual):");
        string pontoPartida = Console.ReadLine();

        if (pontoPartida == ".")
            pontoPartida = Directory.GetCurrentDirectory();

        try
        {
            Console.WriteLine($"\nVerificando conteúdo de: {pontoPartida}\n");
            ListarEstrutura(pontoPartida, 0);
        }
        catch (Exception erro)
        {
            Console.WriteLine("Falha ao acessar o diretório: " + erro.Message);
        }
    }

    static void ListarEstrutura(string local, int profundidade)
    {
        try
        {
            string prefixo = new string('>', profundidade * 2);

            string[] listaArquivos = Directory.GetFiles(local);
            foreach (string arq in listaArquivos)
            {
                Console.WriteLine($"{prefixo} {Path.GetFileName(arq)}");
            }

            string[] pastasInternas = Directory.GetDirectories(local);
            foreach (string pasta in pastasInternas)
            {
                Console.WriteLine($"{prefixo} [{Path.GetFileName(pasta)}]");
                ListarEstrutura(pasta, profundidade + 1);
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Ignorar pastas sem permissão
        }
    }
}

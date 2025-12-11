using System;

namespace AppExemplo
{
    public class Aplicacao
    {
        public static void Main(string[] args)
        {
            int[][] temperaturasRegioes = new int[3][];
            temperaturasRegioes[0] = new int[] { 22, 25, 27 };
            temperaturasRegioes[1] = new int[] { 18, 20 };
            temperaturasRegioes[2] = new int[] { 30, 32, 29, 31 };

            Console.WriteLine("--- Registro de Temperaturas ---");
            for (int r = 0; r < temperaturasRegioes.Length; r++)
            {
                Console.Write($"Região {r}: ");
                for (int t = 0; t < temperaturasRegioes[r].Length; t++)
                {
                    Console.Write(temperaturasRegioes[r][t] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nDigite uma temperatura para pesquisar:");
            string entrada = Console.ReadLine();
            if (!int.TryParse(entrada, out int temperaturaBusca))
            {
                Console.WriteLine("Entrada inválida. Execute e digite um número inteiro.");
                return;
            }

            bool encontrada = PesquisaSequencial(temperaturasRegioes, temperaturaBusca);

            if (encontrada)
                Console.WriteLine($"A temperatura {temperaturaBusca} foi localizada no registro.");
            else
                Console.WriteLine($"A temperatura {temperaturaBusca} NÃO foi encontrada.");
        }

        static bool PesquisaSequencial(int[][] dados, int alvo)
        {
            for (int i = 0; i < dados.Length; i++)
            {
                for (int j = 0; j < dados[i].Length; j++)
                {
                    if (dados[i][j] == alvo)
                    {
                        Console.WriteLine($"[DEBUG] Encontrada na Região {i}, Medição {j}");
                        return true;
                    }
                }
            }
            return false;
        }
    }
}

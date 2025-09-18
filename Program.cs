using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese orden de la matriz: ");
        
        // Lee entrada de usuario y la convierte en entero
        string? input = Console.ReadLine();
        int n = int.Parse(input ?? "0");

        int[,] matriz = new int[n, n];

        // Llenar la matriz con la fórmula Celda[i][j] = i + j
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matriz[i, j] = i + j;
            }
        }

        // Mostrar matriz completa
        Console.WriteLine("\nMatriz completa:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }

        // Mostrar triangular inferior
        Console.WriteLine("\nTriangular inferior:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (j <= i)
                    Console.Write(matriz[i, j] + "\t");
                else
                    Console.Write("\t");
            }
            Console.WriteLine();
        }
    }
}
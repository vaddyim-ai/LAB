
using System;
using System.Data;

class Program
{
    static void Main()
    {
        int n;
        int m;

        Console.Write("Введіть кількість рядків N: ");
        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.WriteLine("Некоректна кількість рядків!");
            Console.Write("Введіть кількість рядків N: ");
        }

        Console.Write("Введіть кількість стовпців M: ");
        while (!int.TryParse(Console.ReadLine(), out m) || m <= 0)
        {
            Console.WriteLine("Некоректна кількість стовпців!");
            Console.Write("Введіть кількість стовпців M: ");
        }

        double[,] matrix = new double[n, m];
        Random rand = new Random();

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                double x = -24.9 + rand.NextDouble() * (60.3 - (-24.9));
                matrix[i, j] = Math.Round(x, 1);
            }
        }

        Console.WriteLine("\nПочаткова матриця:");

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write($"{matrix[i, j],8:F1}");
            }
            Console.WriteLine();
        }

        int count = 0;

        for(int i = 0; i < n; i++)
        {
            bool hasHegative = false;
        
            for(int j = 0; j < m; j++)
            {
                
                    if(matrix[i, j] < 0)
                    {
                    hasHegative = true;
                    break;
                    }

            }
            if (!hasHegative)
                {
                    count++;
                }
        }
        Console.WriteLine("Кількість рядків без від'ємних елементів: " + count);

        double[] rowSums = new double[n];



        for(int i = 0; i < n; i++)
        {
            double suma = 0;

            for(int j = 0; j < m; j++)
            {
                suma += matrix[i, j];
            }

            rowSums[i] = suma;
        }



        for(int k = 0; k < n; k++)
        {

        double maxSuma = rowSums[k];

        int index = k;
        for(int i = k; i < n; i++)
        {
            if(maxSuma < rowSums[i])
            {
                maxSuma = rowSums[i];
                index = i;
            }
        }

        double temple = 0;
        for(int j = 0; j < m; j++)
        {
            temple = matrix[k, j];
            matrix[k, j] = matrix[index, j];
            matrix[index, j] = temple;
            
        }

        double templeSum = k;
        templeSum = rowSums[k];
        rowSums[k] = rowSums[index];
        rowSums[index] = templeSum;
        }
      
        Console.WriteLine("\nМатриця після сортування рядків:");

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write($"{matrix[i, j],8:F1}");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nСуми рядків після сортування:");

        for (int i = 0; i < n; i++)
        {
        Console.WriteLine($"Рядок {i + 1}: сума = {rowSums[i]:F1}");
        }
    }
}

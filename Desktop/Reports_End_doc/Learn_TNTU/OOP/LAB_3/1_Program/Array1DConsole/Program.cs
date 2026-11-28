using System;

class Program
{
    
    static void Main()
    {
        int n;

        Console.Write("Введіть розмір масиву: ");
        while(!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.WriteLine("Некоректни йрозмір!!!");
            Console.Write("Введіть розмір масиву: ");
        }

        double[] arr = new double[n];
        Random rand = new Random();
        double x;

        for(int i = 0; i < n; i++)
        {
            x = -28.35 + rand.NextDouble() * (12.91 - (-28.35));
            arr[i] = Math.Round(x, 2);
        }

        for(int i = 0; i < n; i++)
        {
            Console.WriteLine(arr[i]);
        }

        double product = 1.0;
        bool found = false;
        for(int i = 0; i < n; i++)
        {
         if(arr[i] < 0)
            {
                product *= i;
                found = true;
            }   
        }
        if(found != true)
        {
            Console.WriteLine("Немає відємних чисел!");
        }
        else
        {
            Console.WriteLine("Результат: " + product);

        }



        int k;
        Console.Write("Введіть K: ");
        while(!int.TryParse(Console.ReadLine(), out k) || k < 1 || k > n)
        {
            Console.WriteLine("Некоректне число K!");
            Console.Write("Введіть K: ");

        }

        double temple = arr[0];
        for(int i = 0; i < k; i++)
        {
            int maxIndex = i;
            for(int j = i + 1; j < k; j++)
            {
                if(arr[maxIndex] < arr[j])
                {
                    maxIndex = j;
                }
            }
            temple = arr[i];
            arr[i] = arr[maxIndex];
            arr[maxIndex] = temple;

        }

        Console.Write("Після сортування: ");
        for(int i = 0; i < n; i++)
        {
            Console.Write(arr[i] + "  ");
        }
        Console.WriteLine();
    }
}
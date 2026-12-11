using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите N: ");
        int n = Convert.ToInt32(Console.ReadLine());
        int[,] a = new int[n, n];

        int k = n * n;

        for (int j = a.GetLength(1) - 1; j >= 0; j--)
        {
            if ((n - 1 - j) % 2 == 0)
            {
                for (int i = 0; i < a.GetLength(0); i++)
                {
                    a[i, j] = k;
                    k--;
                }
            }
            else
            {
                for (int i = a.GetLength(0) - 1; i >= 0; i--)
                {
                    a[i, j] = k;
                    k--;
                }
            }
        }

        Console.WriteLine("Результат:");

        for (int i = 0; i < a.GetLength(0); i++)
        {
            for (int j = 0; j < a.GetLength(1); j++)
            {
                Console.Write(a[i, j] + "\t");
            }

            Console.WriteLine();
        }
    }
}
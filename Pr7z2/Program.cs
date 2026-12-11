using System;

class Program
{
    static void Main()
    {
        int[,] a = new int[3, 3];

        Console.WriteLine("Введите элементы матрицы:");

        for (int i = 0; i < a.GetLength(0); i++)
        {
            for (int j = 0; j < a.GetLength(1); j++)
            {
                a[i, j] = int.Parse(Console.ReadLine());
            }
        }

        for (int i = 0; i < a.GetLength(0); i++)
        {
            int sum = 0;

            for (int j = 0; j < a.GetLength(1); j++)
            {
                sum += a[i, j];
            }

            a[i, i] = sum;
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
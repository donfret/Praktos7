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

        for (int j = 0; j < a.GetLength(1); j++)
        {
            int min = 0;
            int max = 0;

            for (int i = 1; i < a.GetLength(0); i++)
            {
                if (a[i, j] < a[min, j])
                    min = i;

                if (a[i, j] > a[max, j])
                    max = i;
            }

            int temp = a[min, j];
            a[min, j] = a[max, j];
            a[max, j] = temp;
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
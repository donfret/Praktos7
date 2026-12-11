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

        int last = -1;

        for (int i = 0; i < a.GetLength(0); i++)
        {
            bool even = true;

            for (int j = 0; j < a.GetLength(1); j++)
            {
                if (a[i, j] % 2 != 0)
                    even = false;
            }

            if (even)
                last = i;
        }

        if (last == -1)
        {
            Console.WriteLine("Строка не найдена");
        }
        else
        {
            Console.WriteLine("Последняя строка из четных чисел:");

            for (int j = 0; j < a.GetLength(1); j++)
                Console.Write(a[last, j] + " ");
        }
    }
}
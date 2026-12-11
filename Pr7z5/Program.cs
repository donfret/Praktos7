using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите N: ");
        int n = Convert.ToInt32(Console.ReadLine());
        int[,] a = new int[n, n];

        int k = n * n;

        int top = 0;
        int bottom = a.GetLength(0) - 1;
        int left = 0;
        int right = a.GetLength(1) - 1;

        while (top <= bottom && left <= right)
        {
            // Нижняя строка: справа налево
            for (int j = right; j >= left; j--)
                a[bottom, j] = k--;

            bottom--;

            // Левый столбец: снизу вверх
            for (int i = bottom; i >= top; i--)
                a[i, left] = k--;

            left++;

            // Верхняя строка: слева направо
            if (top <= bottom)
            {
                for (int j = left; j <= right; j++)
                    a[top, j] = k--;

                top++;
            }

            // Правый столбец: сверху вниз
            if (left <= right)
            {
                for (int i = top; i <= bottom; i++)
                    a[i, right] = k--;

                right--;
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
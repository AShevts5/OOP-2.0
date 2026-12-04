using System;
using static System.Console;

namespace OOP
{
    class k4
    {
        static void Main()
        {
            Write("Размер матрицы N: ");
            int n = int.Parse(ReadLine());
            double[,] a = new double[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Write($"a[{i},{j}] = ");
                    a[i, j] = double.Parse(ReadLine());
                }

            // Поиск максимума на главной и побочной диагоналях
            double max = a[0, 0];
            int maxI = 0, maxJ = 0;

            for (int i = 0; i < n; i++)
            {
                // Главная диагональ
                if (a[i, i] > max) { max = a[i, i]; maxI = i; maxJ = i; }
                // Побочная диагональ
                if (a[i, n - 1 - i] > max) { max = a[i, n - 1 - i]; maxI = i; maxJ = n - 1 - i; }
            }

            // Центр пересечения диагоналей 
            int center = n / 2;

            // Обмен
            double temp = a[maxI, maxJ];
            a[maxI, maxJ] = a[center, center];
            a[center, center] = temp;


            WriteLine("\nМатрица после обмена:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    Write($"{a[i, j],8:F2}");
                WriteLine();
            }
        }
    }
}
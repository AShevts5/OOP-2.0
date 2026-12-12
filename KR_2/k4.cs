using System;
using static System.Console;

namespace OOP;

class k4
{
    static void Main1(string[] args)
    {
        int n;
        do
        {
            Write("Размер матрицы N (нечетное число): ");
            n = int.Parse(ReadLine());

            if (n <= 0 || n % 2 == 0)
                WriteLine("Диагонали пересекаются только при нечетном N.");
        }
        while (n <= 0 || n % 2 == 0);

        double[,] a = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Write($"a[{i},{j}] = ");
                a[i, j] = double.Parse(ReadLine());
            }
        }

        WriteLine();
        WriteLine("Исходная матрица:");
        PrintMatrix(a, n);

        WriteLine();
        WriteLine("Главная диагональ:");
        for (int i = 0; i < n; i++)
            Write($"{a[i, i],8:F2}");
        WriteLine();

        WriteLine("Побочная диагональ:");
        for (int i = 0; i < n; i++)
            Write($"{a[i, n - 1 - i],8:F2}");
        WriteLine();

        double mainMax = a[0, 0];
        for (int i = 1; i < n; i++)
        {
            if (a[i, i] > mainMax)
                mainMax = a[i, i];
        }

        double secondaryMax = a[0, n - 1];
        for (int i = 1; i < n; i++)
        {
            if (a[i, n - 1 - i] > secondaryMax)
                secondaryMax = a[i, n - 1 - i];
        }

        WriteLine();
        WriteLine($"Максимум главной диагонали: {mainMax:F2}");
        for (int i = 0; i < n; i++)
        {
            if (a[i, i] == mainMax)
                WriteLine($"  позиция [{i},{i}]");
        }

        WriteLine($"Максимум побочной диагонали: {secondaryMax:F2}");
        for (int i = 0; i < n; i++)
        {
            if (a[i, n - 1 - i] == secondaryMax)
                WriteLine($"  позиция [{i},{n - 1 - i}]");
        }

        int center = (n - 1) / 2;
        WriteLine($"Элемент на пересечении диагоналей: {a[center, center]:F2}, позиция [{center},{center}]");

        double max = mainMax;
        if (secondaryMax > mainMax)
            max = secondaryMax;

        int maxI = 0;
        int maxJ = 0;
        bool found = false;

        for (int i = 0; i < n && !found; i++)
        {
            if (a[i, i] == max)
            {
                maxI = i;
                maxJ = i;
                found = true;
            }
        }

        for (int i = 0; i < n && !found; i++)
        {
            if (a[i, n - 1 - i] == max)
            {
                maxI = i;
                maxJ = n - 1 - i;
                found = true;
            }
        }

        WriteLine($"Наибольший элемент среди обеих диагоналей: {max:F2}, позиция [{maxI},{maxJ}]");
        WriteLine("Его меняем местами с элементом на пересечении.");

        double temp = a[maxI, maxJ];
        a[maxI, maxJ] = a[center, center];
        a[center, center] = temp;

        WriteLine();
        WriteLine("Матрица после обмена:");
        PrintMatrix(a, n);
    }

    static void PrintMatrix(double[,] a, int n)
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Write($"{a[i, j],8:F2}");
            WriteLine();
        }
    }
}
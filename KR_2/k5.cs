using System;
using static System.Console;

namespace OOP
{
    class k5
    {
        static void Main()
        {
            Write("Длина последовательности N: ");
            int n = int.Parse(ReadLine());
            int[] seq = new int[n];
            Write("Элементы последовательности через пробел: ");
            string[] parts = ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < n; i++)
                seq[i] = int.Parse(parts[i]);

            // Ввод матрицы N×N
            double[,] matrix = new double[n, n];
            WriteLine("Введите матрицу:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Write($"m[{i},{j}] = ");
                    matrix[i, j] = double.Parse(ReadLine());
                }

            // 1) Замена нулями + 2) подсчёт количества и суммы
            int count = 0;
            double sum = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    bool evenSum = (i + j) % 2 == 0;
                    bool existsInSeq = seq.Contains((int)matrix[i, j]);

                    if (evenSum && existsInSeq)
                    {
                        sum += matrix[i, j];
                        count++;
                        matrix[i, j] = 0;
                    }
                }
            }

            WriteLine("\nИзменённая матрица:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    Write($"{matrix[i, j],8:F2}");
                WriteLine();
            }

            WriteLine($"\nКоличество заменённых элементов: {count}");
            WriteLine($"Сумма заменённых элементов: {sum:F2}");
        }
    }
}
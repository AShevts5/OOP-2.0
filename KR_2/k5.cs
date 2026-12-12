using System;
using static System.Console;

namespace OOP;

class k5
{
    static void Main1(string[] args)
    {
        Write("Длина последовательности n: ");
        int seqLen = int.Parse(ReadLine());

        int[] seq = new int[seqLen];
        WriteLine($"Введите {seqLen} элементов последовательности через пробел:");
        string[] parts = ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < seqLen; i++)
            seq[i] = int.Parse(parts[i]);

        Write("Размерность матрицы N: ");
        int n = int.Parse(ReadLine());

        int[,] matrix = new int[n, n];
        WriteLine($"Введите матрицу {n} x {n} по строкам, элементы через пробел:");

        for (int i = 0; i < n; i++)
        {
            Write($"Строка {i + 1}: ");
            string[] row = ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int j = 0; j < n; j++)
                matrix[i, j] = int.Parse(row[j]);
        }

        WriteLine();
        WriteLine("Исходная матрица:");
        PrintMatrix(matrix, n);

        int count = 0;
        long sum = 0;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                bool evenIndexSum = (i + j) % 2 == 0;
                bool existsInSequence = false;

                for (int k = 0; k < seq.Length; k++)
                {
                    if (seq[k] == matrix[i, j])
                    {
                        existsInSequence = true;
                        break;
                    }
                }

                if (evenIndexSum && existsInSequence)
                {
                    sum += matrix[i, j];
                    count++;
                    matrix[i, j] = 0;
                }
            }
        }

        WriteLine();
        WriteLine("Условие замены: сумма индексов четная и значение есть в последовательности");
        WriteLine("Матрица после замены:");
        PrintMatrix(matrix, n);

        WriteLine();
        WriteLine($"Количество замененных элементов: {count}");
        WriteLine($"Сумма замененных элементов: {sum}");
    }

    static void PrintMatrix(int[,] matrix, int n)
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Write($"{matrix[i, j],6}");
            WriteLine();
        }
    }
}
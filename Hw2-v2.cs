using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Enter row: ");
        int row = int.Parse(Console.ReadLine());

        Console.Write("Enter col: ");
        int col = int.Parse(Console.ReadLine());

        List<List<double>> numbers = new List<List<double>>();

        for (int i = 0; i < row; i++)
        {
            Console.WriteLine("Row " + (i + 1));
            List<double> temp = new List<double>();

            for (int j = 0; j < col; j++)
            {
                Console.Write("Enter number" + (j + 1) + ": ");
                double num = double.Parse(Console.ReadLine());
                temp.Add(num);
            }

            numbers.Add(temp);
        }

        double sum = 0;
        int count = 0;

        Console.WriteLine("\nThe numbers are:");
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                Console.Write(numbers[i][j] + " ");
                sum += numbers[i][j];
                count++;
            }
            Console.WriteLine();
        }

        double average = sum / count;

        Console.WriteLine("\nSum: " + sum + " ; Average: " + average);
        Console.ReadKey();
    }
}

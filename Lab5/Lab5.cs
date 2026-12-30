using System;

class Program
{
    static void Main(string[] args)
    {
        int[] goldInRounds = {34, 12, 78, 5, 91, 23, 45, 67, 10, 56};

        int[,] map =
        {
            { 5, 0, 12, 3},
            { 8, 15, 2, 0},
            { 4, 7, 20, 6}
        };

        WriteHeadline("Report from ex. 1:");
        WriteData(goldInRounds);
        WriteHeadline("Map (3 x 4):");
        WriteData(map);
    }

    static void WriteHeadline(string text)
    {
        Console.WriteLine(text);
    }

    static void WriteData(int[] data)
    {
        for (int i = 0; i < data.Length; i++)
        {
            Console.Write(data[i] + " ");
        }
    Console.WriteLine();
    }

    static void WriteData(int[,] data)
    {
        int rows = data.GetLength(0);
        int columns = data.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                Console.Write(data[i, j] + " ");
            }

            Console.WriteLine();
        }
    }

    static int CountSum(int[] data)
    {
        if (data == null || data.Length == 0)
        {
            return 0;
        }        

        int sum = 0;
        
        for (int i = 0; i < data.Length; i++)
        {
            sum = sum + data[i];
        }

        return sum;
    }

    static double CountAverage(int[] data)
    {
        if (data == null || data.Length == 0)
        {
            return 0;
        }

        int sum = CountSum(data);
        double average = (double)sum / data.Length;
        return average;
    }

    static int FindMaximum(int[] data)
    {
        if (data == null || data.Length == 0)
        {
            return 0;
        }

        int max = data [0];

        for (int i = 1; i < data.Length; i++)
        {
            if (data[i] > max)
            {
                max = data[i];
            }
        }

        return max;
    }
}
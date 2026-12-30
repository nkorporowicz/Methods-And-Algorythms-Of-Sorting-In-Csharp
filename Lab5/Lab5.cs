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

        int[] copyGold = CopyArray(goldInRounds);

        WriteHeadline("Before sorting:");
        WriteData(copyGold);

        BubbleSort(copyGold);

        WriteHeadline("After sorting:");
        WriteData(copyGold);

        int[] copyGoldSelection = CopyArray(goldInRounds);

        WriteHeadline("Selection Sort - before sorting:");
        WriteData(copyGoldSelection);

        SortingByChoosing(copyGoldSelection);

        WriteHeadline("Selection Sort - after sorting:");
        WriteData(copyGoldSelection);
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

    static int[] CopyArray(int[] data)
    {
        int[] copy = new int[data.Length];

        for (int i = 0; i < data.Length; i++)
        {
            copy[i] = data[i];
        }

        return copy;
    }

    static void BubbleSort(int[] data)
    {
        for (int i = 0; i < data.Length - 1; i++)
        {
            for (int j = 0; j < data.Length - 1; j++)
            {
                if (data[j] > data[j + 1])
                {
                    int help = data[j];
                    data[j] = data[j + 1];
                    data[j + 1] = help;
                }
            }
        }
    }

    static void SortingByChoosing(int[] data)
    {
        for (int i = 0; i < data.Length - 1; i++)
        {
            int indexMinimum = 1;

            for (int j = i + 1; j < data.Length; j++)
            {
                if (data[j] < data[indexMinimum])
                {
                    indexMinimum = j;
                }
            }

            if (indexMinimum != i)
            {
                int help = data[i];

                data[i] = data[indexMinimum];

                data[indexMinimum] = help;
            }
        }
    }
}
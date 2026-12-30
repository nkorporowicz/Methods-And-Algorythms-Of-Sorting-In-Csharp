using System;

class Program
{
    static void Main(string[] args)
    {
        int[] goldInRounds = {34, 12, 78, 5, 91, 23, 45, 67, 10, 56};
        writeHeadline("Report from ex. 1:");
        writeData(goldInRounds);
    }
    static void writeHeadline(string text)
    {
        Console.WriteLine(text);
    }

    static void writeData(int[] data)
    {
        for (int i = 0; i < data.Length; i++)
        {
            Console.Write(data[i] + " ");
        }
    Console.WriteLine();
    }
}
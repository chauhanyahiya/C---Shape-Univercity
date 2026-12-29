using System;

class Program
{
    static void Main()
    {
        int[,] numbers = new int[2, 3];

        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                Console.Write("Enter element [" + row + "," + col + "]: ");
                numbers[row, col] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("Two-dimensional array:");
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 3; col++)
                Console.Write(numbers[row, col] + "\t");
            Console.WriteLine();
        }
    }
}

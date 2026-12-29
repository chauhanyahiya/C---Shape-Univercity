using System;

class Program
{
    static void Main()
    {
        int[][] numbers = new int[3][];
        numbers[0] = new int[2];
        numbers[1] = new int[3];
        numbers[2] = new int[4];

        for (int row = 0; row < numbers.Length; row++)
        {
            for (int col = 0; col < numbers[row].Length; col++)
            {
                Console.Write("Enter element [" + row + "][" + col + "]: ");
                numbers[row][col] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("Jagged array elements:");
        for (int row = 0; row < numbers.Length; row++)
        {
            foreach (int value in numbers[row])
                Console.Write(value + " ");
            Console.WriteLine();
        }
    }
}

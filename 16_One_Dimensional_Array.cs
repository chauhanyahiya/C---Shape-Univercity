using System;

class Program
{
    static void Main()
    {
        int[] numbers = new int[5];

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write("Enter element " + (i + 1) + ": ");
            numbers[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Array elements:");
        for (int i = 0; i < numbers.Length; i++)
            Console.Write(numbers[i] + " ");
        Console.WriteLine();
    }
}

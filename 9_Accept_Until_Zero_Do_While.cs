using System;

class Program
{
    static void Main()
    {
        int number;
        do
        {
            Console.Write("Enter a number (0 to stop): ");
            number = int.Parse(Console.ReadLine());
            if (number != 0)
                Console.WriteLine("You entered: " + number);
        }
        while (number != 0);

        Console.WriteLine("Zero entered. Program ended.");
    }
}

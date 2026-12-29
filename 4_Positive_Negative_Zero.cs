using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        double number = double.Parse(Console.ReadLine());

        if (number > 0)
            Console.WriteLine("Positive number");
        else if (number < 0)
            Console.WriteLine("Negative number");
        else
            Console.WriteLine("Zero");
    }
}

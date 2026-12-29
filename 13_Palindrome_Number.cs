using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine());

        if (number < 0)
        {
            Console.WriteLine("Not a palindrome");
            return;
        }

        int original = number;
        long reversed = 0;
        while (number > 0)
        {
            reversed = reversed * 10 + number % 10;
            number /= 10;
        }

        if (original == reversed)
            Console.WriteLine("Palindrome number");
        else
            Console.WriteLine("Not a palindrome");
    }
}

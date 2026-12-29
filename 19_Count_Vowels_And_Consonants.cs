using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a string: ");
        string input = Console.ReadLine();

        int vowels = 0, consonants = 0;
        foreach (char ch in input)
        {
            if (char.IsLetter(ch))
            {
                char letter = char.ToLower(ch);
                if ("aeiou".IndexOf(letter) >= 0)
                    vowels++;
                else
                    consonants++;
            }
        }

        Console.WriteLine("Vowels = " + vowels);
        Console.WriteLine("Consonants = " + consonants);
    }
}

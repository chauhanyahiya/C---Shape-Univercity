using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter n: ");
        int n = int.Parse(Console.ReadLine());

        // a) 1 2 3 ... n
        Console.Write("a) ");
        for (int i = 1; i <= n; i++)
            Console.Write(i + " ");
        Console.WriteLine();

        // b) 1 3 5 ... up to n (odd numbers)
        Console.Write("b) ");
        for (int i = 1; i <= n; i += 2)
            Console.Write(i + " ");
        Console.WriteLine();

        // c) 2 + 4 + 6 + ... up to n (even-number sum)
        int evenSum = 0;
        Console.Write("c) ");
        for (int i = 2; i <= n; i += 2)
        {
            Console.Write(i);
            if (i + 2 <= n) Console.Write(" + ");
            evenSum += i;
        }
        Console.WriteLine(" = " + evenSum);

        // d) 1 + 4 + 7 + ... up to n
        int apSum = 0;
        Console.Write("d) ");
        bool first = true;
        for (int i = 1; i <= n; i += 3)
        {
            if (!first) Console.Write(" + ");
            Console.Write(i);
            first = false;
            apSum += i;
        }
        Console.WriteLine(" = " + apSum);

        // e) Fibonacci series, n terms
        Console.Write("e) ");
        long x = 0, y = 1;
        for (int i = 1; i <= n; i++)
        {
            Console.Write(x + " ");
            long next = x + y;
            x = y;
            y = next;
        }
        Console.WriteLine();

        // f) 1, 2, 2, 4, 8 ... each term is product of previous two
        Console.Write("f) ");
        long p = 1, q = 2;
        if (n >= 1) Console.Write(p + " ");
        if (n >= 2) Console.Write(q + " ");
        for (int i = 3; i <= n; i++)
        {
            long next = p * q;
            Console.Write(next + " ");
            p = q;
            q = next;
        }
        Console.WriteLine();
    }
}

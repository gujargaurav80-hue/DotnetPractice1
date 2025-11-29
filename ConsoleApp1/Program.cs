using System;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Console.WriteLine("Fibonacci Series Generator");

int ReadPositiveInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (int.TryParse(input, out var value) && value > 0)
        {
            return value;
        }

        Console.WriteLine("Please enter a positive integer.");
    }
}

void PrintFibonacci(int terms)
{
    // Iterative approach — efficient and safe for large term counts.
    if (terms == 1)
    {
        Console.WriteLine("0");
        return;
    }

    long a = 0;
    long b = 1;

    Console.Write("0");
    if (terms > 1)
    {
        Console.Write(", 1");
    }

    for (int i = 2; i < terms; i++)
    {
        long next = a + b;
        Console.Write($", {next}");
        a = b;
        b = next;
    }

    Console.WriteLine();
}

int n = ReadPositiveInt("Enter the number of terms to generate: ");
PrintFibonacci(n);

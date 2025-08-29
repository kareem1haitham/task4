using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
         CheckNumbers();

         CheckString();
    }

    static void CheckNumbers()
    {
        Console.Write("Enter integers separated by space: ");
        string input = Console.ReadLine();
        string[] parts = input.Split(' ');
        List<int> numbers = new List<int>();

        foreach (var part in parts)
        {
            int num = int.Parse(part);
            if (numbers.Contains(num))
            {
                Console.WriteLine("Duplicate number found: " + num);
                return;
            }
            numbers.Add(num);
        }

        Console.WriteLine("All numbers are unique!");
    }

    static void CheckString()
    {
        Console.Write("Enter a string: ");
        string input = Console.ReadLine();

        string vowels = "aeiouAEIOU";
        bool hasVowel = false;

        foreach (char c in input)
        {
            if (vowels.Contains(c))
            {
                hasVowel = true;
                break;
            }
        }

        if (hasVowel)
            Console.WriteLine("The string contains at least one vowel.");
        else
            Console.WriteLine("The string does not contain any vowels.");
    }
}

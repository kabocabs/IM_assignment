using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine().ToUpper(); // Convert to uppercase for uniformity

            string vowels = "AEIOU";

            foreach (char c in name)
            {
                if (char.IsLetter(c)) // Only check letters
                {
                    if (vowels.Contains(c))
                    {
                        Console.WriteLine($"Vowel - {c}");
                    }
                    else
                    {
                        Console.WriteLine($"Consonant - {c}");
                    }
                }
            }
        }
    }
}

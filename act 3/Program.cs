using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;


namespace act_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int n = int.Parse(Console.ReadLine());

            // Algorithm 1: Iterative
            Stopwatch sw1 = Stopwatch.StartNew();
            long sumIterative = SumIterative(n);
            sw1.Stop();

            // Algorithm 2: Formula
            Stopwatch sw2 = Stopwatch.StartNew();
            long sumFormula = SumFormula(n);
            sw2.Stop();

            // Show results
            Console.WriteLine("\n--- Results ---");
            Console.WriteLine($"Iterative Algorithm: {sumIterative} (Time: {sw1.ElapsedTicks} ticks)");
            Console.WriteLine($"Formula Algorithm:   {sumFormula} (Time: {sw2.ElapsedTicks} ticks)");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Algorithm 1: Iterative O(n)
        static long SumIterative(int n)
        {
            long sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += i;
            }
            return sum;
        }

        // Algorithm 2: Formula O(1)
        static long SumFormula(int n)
        {
            return (long)n * (n + 1) / 2;
        }
    }
}
    


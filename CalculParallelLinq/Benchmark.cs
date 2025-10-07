using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace CalculParallelLinq
{
    // SOLID principle down there 
    // Single Responsibility Principle
    // Open Closed Principle
    // Liskov Substitution
    // Interface Segregation Principle
    // Dependency Inversion 
    // functional programming is very good at SRP
    public static class Benchmark
    {
        public static void Run(Action a, [CallerMemberName] string label = null)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            a();
            stopwatch.Stop();
            Console.WriteLine($"  {label} {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}

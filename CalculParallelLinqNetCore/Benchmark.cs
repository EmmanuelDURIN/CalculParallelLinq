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

    // functional programming is very good at Single Responsibility Principle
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
        public static T Make<T>(Func<T> f, [CallerMemberName] string label = null)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            T t = f();
            stopwatch.Stop();
            Console.WriteLine($"  {label} {stopwatch.ElapsedMilliseconds} ms");
            return t;
        }
    }
}

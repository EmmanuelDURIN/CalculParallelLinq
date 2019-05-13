using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CalculParallelLinq
{
  class Program
  {
    static void Main(string[] args)
    {
      double xMin = 0;
      double xMax = Math.PI / 2;
      const int nbSamples = 10_000_000;
    
      Func<double, double> f = Math.Cos;
      CalculSomme(xMin, xMax, nbSamples, f);
      CalculSommeLinq(xMin, xMax, nbSamples, f);
      CalculSommeParallele(xMin, xMax, nbSamples, f);
      //CalculSuite(intervalLength, x =>
      //{
      //  System.Diagnostics.Debug.WriteLine("Thread : {0}; i : {1}", Thread.CurrentThread.ManagedThreadId, x);
      //  return x;
      //});
    }
    private static void CalculSomme(double xMin, double xMax, int nbSamples,
      Func<double, double> f)
    {
      double somme = 0.0;
      double intervalLength = xMax - xMin;
      double stepWidth = intervalLength / nbSamples;
      Stopwatch stopwatch = new Stopwatch();
      stopwatch.Start();
      for (long i = 0; i < nbSamples; i++)
      {
        double x = xMin + i * stepWidth;
        double height = f(x);
        somme += height;
      }
      somme *= intervalLength / nbSamples;
      stopwatch.Stop();
      Console.WriteLine($"Elapsed time {stopwatch.ElapsedMilliseconds} ms");
      Console.WriteLine("Surface is " + somme);
    }
    private static void CalculSommeLinq(double xMin, double xMax, int nbSamples, Func<double, double> f)
    {
      double somme = 0.0;
      double intervalLength = xMax - xMin;
      double stepWidth = intervalLength / nbSamples;

      Stopwatch stopwatch = new Stopwatch();
      stopwatch.Start();
      somme = Enumerable.Range(0, nbSamples)
        .Sum(i => f(i * stepWidth + xMin))
        * intervalLength / nbSamples;

      stopwatch.Stop();
      Console.WriteLine($"Elapsed time {stopwatch.ElapsedMilliseconds} ms");
      Console.WriteLine("Surface is " + somme);
    }
    private static void CalculSommeParallele(double xMin, double xMax, int nbSamples, Func<double, double> f)
    {
      double somme = 0.0;
      double intervalLength = xMax - xMin;
      double stepWidth = intervalLength / nbSamples;

      Stopwatch stopwatch = new Stopwatch();
      stopwatch.Start();
      somme = Enumerable.Range(0, nbSamples)
        .AsParallel()
        .Sum(i => f(i * stepWidth + xMin))
        * intervalLength / nbSamples;

      stopwatch.Stop();
      Console.WriteLine($"Elapsed time {stopwatch.ElapsedMilliseconds} ms");
      Console.WriteLine("Surface is " + somme);
    }
    private static void CalculSuite(double intervalLength, Func<double, double> f)
    {
      int t0 = Environment.TickCount;
      var query = Enumerable.Range(0, 100)
          .AsParallel()
          .AsOrdered()
          .Select(i => f(i));
      foreach (var number in query)
      {
        Debug.WriteLine("foreach, threadid: {0} at {2,10:HH:mm:ss}", 
          Thread.CurrentThread.ManagedThreadId, DateTime.Now);
      }
      int t1 = Environment.TickCount;
      Console.WriteLine("Elapsed time for Ordered PLinq " + (t1 - t0) + " ms");
    }
  }
}

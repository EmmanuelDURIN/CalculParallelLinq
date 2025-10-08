using CalculParallelLinq;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CalculParallelLinqNetCore
{
    class Program
    {
        static void Main(string[] args)
        {
            double xMin = 0;
            double xMax = Math.PI / 2;
            const int nbSamples = 1000_000_000;

            // Parallel.For always wins
            //Func<double, double> f = Math.Cos;
            // Parallel.For and Parallel.Linq win
            //Func<double, double> f = x => { Thread.Sleep(1); return Math.Cos(x); };
            Func<double, double> f = Math.Cos;
            Func<double, double> f2 = x => { Thread.Sleep(1); return x * x; };

            CalculSommeBenchmarkRun(xMin, xMax, nbSamples, f);
            CalculSommeLinqBenchmarkRun(xMin, xMax, nbSamples, f);
            CalculSommeParalleleBenchmarkRun(xMin, xMax, nbSamples, f);
            CalculSommeParallelForBenchmarkRun(xMin, xMax, nbSamples, f);
            //CalculSuite(intervalLength, x =>
            //{
            //  System.Diagnostics.Debug.WriteLine("Thread : {0}; i : {1}", Thread.CurrentThread.ManagedThreadId, x);
            //  return x;
            //});
        }
        private static void CalculSomme(double xMin, double xMax, int nbSamples,
          Func<double, double> f)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            double somme = 0.0;
            double intervalLength = xMax - xMin;
            double stepWidth = intervalLength / nbSamples;
            for (long i = 0; i < nbSamples; i++)
            {
                double x = xMin + i * stepWidth;
                double height = f(x);
                somme += height;
            }
            somme *= stepWidth;
            stopwatch.Stop();
            long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
            Console.WriteLine($"Elapsed time {elapsedMilliseconds} ms");
            Console.WriteLine("Surface is " + somme);
        }
        private static void CalculSommeParallelLinq(double xMin, double xMax, int nbSamples, Func<double, double> f)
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
            long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
            Console.WriteLine($"Elapsed time {elapsedMilliseconds} ms");
            Console.WriteLine("Surface is " + somme);
        }
        private static void CalculSommeParallelForBenchmarkRun(double xMin, double xMax, int nbSamples, Func<double, double> f)
            => Benchmark.Run(() => CalculSommeParallelFor(xMin, xMax, nbSamples, f));
        private static void CalculSommeParallelFor(double xMin, double xMax, int nbSamples, Func<double, double> f)
        {
            double somme = 0.0;
            double intervalLength = xMax - xMin;
            double stepWidth = intervalLength / nbSamples;

            object privateLock = new object();
            Parallel.For(
                0,
                nbSamples,
                localInit: () => 0.0,
                // pas besoin de verrou car c'est une addition locale à un thread
                body: (i, state, previousResult) => f(i * stepWidth + xMin) * stepWidth
                                                        + previousResult
                ,
                localFinally: threadLocalResult =>
                {
                    // besoin de verrou car c'est une addition par tous les threads sur une var. partagée
                    //lock (privateLock)
                    //{
                    //    // Not thread safe
                    //    somme += threadLocalResult;
                    //}
                    InterlockedExtension.Add(ref somme, threadLocalResult);
                }
            );
            Console.WriteLine("Surface is " + somme);
        }

        private static void CalculSommeBenchmarkRun(double xMin, double xMax, int nbSamples, Func<double, double> f)
            => Benchmark.Run(() => CalculSomme(xMin, xMax, nbSamples, f));
        //private static void CalculSommeLinq(double xMin, double xMax, int nbSamples, Func<double, double> f)
        //{
        //    double somme = 0.0;
        //    double intervalLength = xMax - xMin;
        //    double stepWidth = intervalLength / nbSamples;

        //    Stopwatch stopwatch = new Stopwatch();
        //    stopwatch.Start();
        //    somme = Enumerable.Range(0, nbSamples)
        //                      .Sum(i => f(i * stepWidth + xMin))
        //                      * intervalLength / nbSamples;

        //    stopwatch.Stop();
        //    long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
        //    Console.WriteLine($"Elapsed time {elapsedMilliseconds} ms");
        //    Console.WriteLine("Surface is " + somme);
        //}
        private static double CalculSommeLinq(double xMin, double xMax, int nbSamples, Func<double, double> f)
        {
            double somme = 0.0;
            double intervalLength = xMax - xMin;
            double stepWidth = intervalLength / nbSamples;
            somme = Enumerable.Range(0, nbSamples)
             .Sum(i => f(i * stepWidth + xMin))
             * intervalLength / nbSamples;
            Console.WriteLine("Surface is " + somme);
            return somme;
        }
        private static void CalculSommeLinqBenchmarkRun(double xMin, double xMax, int nbSamples, Func<double, double> f)
            => Benchmark.Run(() => CalculSommeLinq(xMin, xMax, nbSamples, f));
        private static void CalculSommeParalleleBenchmarkRun(double xMin, double xMax, int nbSamples, Func<double, double> f)
        {
            double somme = 0.0;
            double intervalLength = xMax - xMin;
            double stepWidth = intervalLength / nbSamples;

            Benchmark.Run(() =>
            {
                somme = Enumerable.Range(0, nbSamples)
                                  .AsParallel()
                                  .Sum(i => f(i * stepWidth + xMin))
                                  * intervalLength / nbSamples;
            });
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
    public static class EnumerableExtension
    {
        public static System.Collections.Generic.IEnumerable<double> Range(double min, double dx, long nbSamples)
        {
            for (long i = 0; i < nbSamples; i++)
            {
                yield return min + dx * i;
            }
        }
    }
}


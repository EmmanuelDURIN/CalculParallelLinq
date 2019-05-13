using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CalculParallelLinq
{
  public static class Benchmark
  {
    public static void Run(Action a, [CallerMemberName] String label = "")
    {
      Stopwatch stopwatch = new Stopwatch();
      stopwatch.Start();
      a();
      stopwatch.Stop();
      Console.WriteLine($"${label} {stopwatch.ElapsedMilliseconds} ms");
    }
  }
}

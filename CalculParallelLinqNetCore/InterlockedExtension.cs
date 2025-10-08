using System.Threading;

namespace CalculParallelLinqNetCore
{
    internal class InterlockedExtension
    {
        public static double Add(ref double location1, double value)
        {
            double newCurrentValue = location1; // non-volatile read, so may be stale
            while (true)
            {
                double currentValue = newCurrentValue;
                double newValue = currentValue + value;
                newCurrentValue = Interlocked.CompareExchange(ref location1, newValue, currentValue);
                // For preventing Nan problems
                if (newCurrentValue.Equals(currentValue))
                    return newValue;
            }
        }
    }
}

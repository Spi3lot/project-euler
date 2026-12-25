using System.Diagnostics;
using System.Runtime.Versioning;

using ComputeSharp;

namespace ProjectEulerCSharp;

public partial class Problem719 : IProblem
{
    private const int Offset = 4;
    private const double N = 1e12;

    public static void Solve()
    {
        Console.WriteLine(GpuT(N));
    }

    [SupportedOSPlatform("windows")]
    private static long GpuT(double maxIncl)
    {
        long timestamp = Stopwatch.GetTimestamp();
        double maxSqrt = Math.Sqrt(maxIncl);
        int sqrtN = Convert.ToInt32(Math.Ceiling(maxSqrt));
        long sum = 0;

        using var device = GraphicsDevice.GetDefault();
        using var rbb = device.AllocateReadBackBuffer<int>(sqrtN - Offset + 1);
        using var rwb = device.AllocateReadWriteBuffer<int>(sqrtN - Offset + 1, AllocationMode.Clear);
        Console.WriteLine("init: " + Stopwatch.GetElapsedTime(timestamp));

        timestamp = Stopwatch.GetTimestamp();
        ulong maxN = (ulong) int.BigMul(sqrtN, sqrtN);
        device.For(rwb.Length, 1 << (CountDigits(maxN) - 1), 1, new Shader719(Offset, rwb));
        rwb.CopyTo(rbb);

        foreach (int sqrt in rbb.Span)
        {
            sum += int.BigMul(sqrt, sqrt);
        }

        Console.WriteLine("done: " + Stopwatch.GetElapsedTime(timestamp));
        return sum;
    }

    private static ulong CpuT(double maxIncl)
    {
        ulong sum = 0;
        double maxSqrt = Math.Sqrt(maxIncl);
        int toExclusive = 1 + Convert.ToInt32(Math.Ceiling(maxSqrt));

        Parallel.For(Offset, toExclusive, intSqrt =>
        {
            uint sqrt = (uint) intSqrt;
            ulong n = uint.BigMul(sqrt, sqrt);

            if (IsSqrtOfSNumber(sqrt, n))
            {
                Interlocked.Add(ref sum, n);
            }
        });

        return sum;
    }

    private static bool IsSqrtOfSNumber(uint sqrt, ulong n) => FuseInAllPossibleWaysIteratively(n).Contains(sqrt);
}

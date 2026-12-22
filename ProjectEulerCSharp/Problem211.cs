using System.Diagnostics;

using ILGPU;
using ILGPU.Algorithms;
using ILGPU.Runtime;
using ILGPU.Runtime.OpenCL;

namespace ProjectEulerCSharp;

using BitChunk = long;

public class Problem211 : IProblem
{

    private const int MaxN = 64_000_000;

    private const byte BitsPerChunk = sizeof(BitChunk) * 8;

    public static void Solve()
    {
        Gpu();
    }

    public static void Cpu()
    {
        for (int i = 1; i < MaxN; i++)
        {
            if (IsSigma2PerfectSquare(i)) Console.WriteLine(i);
        }
    }

    private static void Gpu()
    {
        using var context = Context.Create(builder => builder.AllAccelerators().EnableAlgorithms());
        using var accelerator = context.CreateCLAccelerator(0);
        var deviceOutput = accelerator.Allocate1D<BitChunk>((MaxN + BitsPerChunk - 1) / BitsPerChunk);
        var stopwatch = Stopwatch.StartNew();
        var loadedKernel = accelerator.LoadAutoGroupedStreamKernel<Index1D, ArrayView<BitChunk>>(Kernel);
        loadedKernel(MaxN, deviceOutput.View);
        Console.WriteLine(stopwatch.ElapsedMilliseconds + "ms for compilation");
        stopwatch.Restart();
        accelerator.Synchronize();
        BitChunk[] hostOutput = deviceOutput.GetAsArray1D();
        Console.WriteLine(stopwatch.ElapsedMilliseconds + "ms for kernel");
        stopwatch.Restart();
        long sum = 0;
        int n = 0;

        foreach (BitChunk bits in hostOutput)
        {
            for (int j = 0; j < BitsPerChunk; j++)
            {
                if ((bits & ((BitChunk) 1 << j)) != 0) sum += n;
                n++;
            }
        }

        Console.WriteLine(stopwatch.ElapsedMilliseconds + "ms for summation");
        Console.WriteLine(sum);
    }

    /// <summary>
    /// I don't even know how this doesn't seem to cause any concurrency issues
    /// </summary>
    /// <param name="i">Thread index</param>
    /// <param name="output">Output array(view)</param>
    private static void Kernel(Index1D i, ArrayView<BitChunk> output)
    {
        if (i < 1 || i >= MaxN || !IsSigma2PerfectSquare(i)) return;
        int chunkIndex = i / BitsPerChunk;
        int bitIndex = i % BitsPerChunk;
        output[chunkIndex] |= (BitChunk) ((BitChunk) 1 << bitIndex);
    }

    private static bool IsSigma2PerfectSquare(long n)
    {
        long sigma2 = Sigma2(n);
        long sqrt = (long) XMath.Sqrt((double) sigma2);
        return sqrt * sqrt == sigma2;
    }

    private static long Sigma2(long n)
    {
        switch (n)
        {
            case < 1: return -1;
            case 1: return 1;
        }

        long sum = 1 + n * n;
        double sqrt = XMath.Sqrt((double) n);

        for (long i = 2; i < sqrt; i++)
        {
            if (n % i != 0) continue;
            long j = n / i;
            sum += i * i;
            sum += j * j;
        }

        int flooredSqrt = (int) sqrt;
        return flooredSqrt * flooredSqrt == n ? sum + n : sum;
    }

}

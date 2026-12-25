using System.Runtime.Versioning;

using ComputeSharp;

namespace ProjectEulerCSharp;

[SupportedOSPlatform("windows")]
[RequiresDoublePrecisionSupport]
[GeneratedComputeShaderDescriptor]
[ThreadGroupSize(DefaultThreadGroupSizes.X)]
public readonly partial struct Shader719(int offset, ReadWriteBuffer<int> buffer) : IComputeShader
{
    public void Execute()
    {
        if (ThreadIds.X > buffer.Length)
        {
            return;
        }

        int sqrt = offset + ThreadIds.X;
        double n = (double) sqrt * sqrt;

        if (IsSqrtOfSNumber(sqrt, n, ThreadIds.Y))
        {
            buffer[ThreadIds.X] = sqrt;
        }
    }

    private static bool IsSqrtOfSNumber(int sqrt, double n, int fusionSeed)
    {
        int digitCount = CountDigits(n);
        int fuseCount = (int) 1 << (digitCount - 1);
        return fusionSeed < fuseCount && sqrt == Fuse(n, digitCount, fusionSeed);
    }

    private static double Fuse(double n, int digitCount, int fusionSeed)
    {
        double fuse = 0;
        double factor = 1;

        for (int digitIdx = 0; digitIdx < digitCount; digitIdx++)
        {
            double nextN = FloorDiv(n, 10);
            fuse += factor * (n - nextN * 10);
            n = nextN;
            factor = (fusionSeed & 1) != 0 ? factor * 10 : 1;
            fusionSeed >>>= 1;
        }

        return fuse;
    }

    private static double FloorDiv(double n, double divisor)
    {
        const double twoToThe32 = 4294967296;
        double x = n / divisor;

        uint hi = (uint) (x / twoToThe32);
        double hiShifted = hi * twoToThe32;

        uint lo = (uint) (x - hiShifted);
        return lo + hiShifted;
    }

    private static int CountDigits(double n) => n == 0 ? 1 : (int) (1 + Hlsl.Floor(Hlsl.Log10((float) n)));
}

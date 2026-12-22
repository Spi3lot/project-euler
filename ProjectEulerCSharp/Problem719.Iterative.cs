namespace ProjectEulerCSharp;

public partial class Problem719
{
    private static IEnumerable<long> FuseInAllPossibleWaysIteratively(long n)
    {
        byte digitCount = CountDigits(n);
        int fuseCount = 1 << (digitCount - 1);

        for (int fusionSeed = 0; fusionSeed < fuseCount; fusionSeed++)
        {
            yield return Fuse(n, digitCount, fusionSeed);
        }
    }

    private static long Fuse(long n, int digitCount, int fusionSeed)
    {
        long fuse = 0;
        long factor = 1;

        for (int digitIdx = 0; digitIdx < digitCount; digitIdx++)
        {
            fuse += factor * (n % 10);
            n /= 10;
            factor = (fusionSeed & 1) != 0 ? factor * 10 : 1;
            fusionSeed >>>= 1;
        }

        return fuse;
    }

    private static byte CountDigits(long n)
    {
        return n switch
        {
            < 0 => FlooredLog10P1(-n),
            0 => 1,
            > 0 => FlooredLog10P1(n)
        };

        static byte FlooredLog10P1(long n) => Convert.ToByte(1 + Math.Floor(Math.Log10(n)));
    }
}

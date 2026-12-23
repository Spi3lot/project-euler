namespace ProjectEulerCSharp;

public partial class Problem719
{
    private static IEnumerable<ulong> FuseInAllPossibleWaysIteratively(ulong n)
    {
        byte digitCount = CountDigits(n);
        int fuseCount = 1 << (digitCount - 1);

        for (int fusionSeed = 0; fusionSeed < fuseCount; fusionSeed++)
        {
            yield return Fuse(n, digitCount, fusionSeed);
        }
    }

    private static ulong Fuse(ulong n, int digitCount, int fusionSeed)
    {
        ulong fuse = 0;
        ulong factor = 1;

        for (int digitIdx = 0; digitIdx < digitCount; digitIdx++)
        {
            fuse += factor * (n % 10);
            n /= 10;
            factor = (fusionSeed & 1) != 0 ? factor * 10 : 1;
            fusionSeed >>>= 1;
        }

        return fuse;
    }

    private static byte CountDigits(ulong n) => n == 0 ? (byte) 1 : Convert.ToByte(1 + Math.Floor(Math.Log10(n)));
}

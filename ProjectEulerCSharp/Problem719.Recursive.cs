namespace ProjectEulerCSharp;

public partial class Problem719
{
    private static IEnumerable<long> FuseInAllPossibleWaysRecursively(long n)
    {
        return Recurse([.. GetDigits(n).Reverse()]);

        static IEnumerable<long> Recurse(long[] fuse)
        {
            yield return fuse.Sum();

            for (int fusionIndex = 0; fusionIndex < fuse.Length - 1; fusionIndex++)
            {
                long[] nextFuse = new long[fuse.Length - 1];
                long left = fuse[fusionIndex];
                long right = fuse[fusionIndex + 1];
                nextFuse[fusionIndex] = ShlBase10(left, CountDigits(right)) + right;
                fuse.AsSpan(0, fusionIndex).CopyTo(nextFuse);
                fuse.AsSpan(fusionIndex + 2).CopyTo(nextFuse.AsSpan(fusionIndex + 1));

                foreach (long deeper in Recurse(nextFuse))
                {
                    yield return deeper;
                }
            }
        }
    }

    private static IEnumerable<long> GetDigits(long n)
    {
        while (n > 0)
        {
            yield return n % 10;
            n /= 10;
        }
    }

    private static long ShlBase10(long n, byte by) => n * Convert.ToInt64(Math.Pow(10, by));
}

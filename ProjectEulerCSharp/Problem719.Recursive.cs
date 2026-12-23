namespace ProjectEulerCSharp;

public partial class Problem719
{
    private static IEnumerable<ulong> FuseInAllPossibleWaysRecursively(ulong n)
    {
        return Recurse([.. GetDigits(n).Reverse()]);

        static IEnumerable<ulong> Recurse(ulong[] fuse)
        {
            yield return (ulong) fuse.Sum(digit => (long) digit);

            for (int fusionIndex = 0; fusionIndex < fuse.Length - 1; fusionIndex++)
            {
                ulong[] nextFuse = new ulong[fuse.Length - 1];
                ulong left = fuse[fusionIndex];
                ulong right = fuse[fusionIndex + 1];
                nextFuse[fusionIndex] = ShlBase10(left, CountDigits(right)) + right;
                fuse.AsSpan(0, fusionIndex).CopyTo(nextFuse);
                fuse.AsSpan(fusionIndex + 2).CopyTo(nextFuse.AsSpan(fusionIndex + 1));

                foreach (ulong deeper in Recurse(nextFuse))
                {
                    yield return deeper;
                }
            }
        }
    }

    private static IEnumerable<ulong> GetDigits(ulong n)
    {
        while (n > 0)
        {
            yield return n % 10;
            n /= 10;
        }
    }

    private static ulong ShlBase10(ulong n, byte by) => n * Convert.ToUInt64(Math.Pow(10, by));
}

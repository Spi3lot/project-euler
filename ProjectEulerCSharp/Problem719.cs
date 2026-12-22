namespace ProjectEulerCSharp;

public partial class Problem719 : IProblem
{
    private const double N = 1e12;

    public static void Solve()
    {
        Console.WriteLine(T(N));
    }

    private static long T(double maxIncl)
    {
        long sum = 0;
        double maxSqrt = Math.Sqrt(maxIncl);
        int toExclusive = 1 + Convert.ToInt32(Math.Ceiling(maxSqrt));

        Parallel.For(4, toExclusive, sqrt =>
        {
            long n = int.BigMul(sqrt, sqrt);

            if (IsSqrtOfSNumber(sqrt, n))
            {
                Interlocked.Add(ref sum, n);
            }
        });

        return sum;
    }

    private static bool IsSqrtOfSNumber(int sqrt, long n) => FuseInAllPossibleWaysIteratively(n).Contains(sqrt);
}

namespace ProjectEulerCSharp;

public class Problem381 : IProblem
{

    public static void Solve()
    {
        Console.WriteLine(SumS(5, 100));
    }

    private static long SumS(int from, int to)
    {
        long sum = 0;
        for (int p = from; p < to; p++) sum += S(p);
        return sum;
    }

    private static long S(int p)
    {
        long sum = 0;
        for (int k = 1; k <= 5; k++) sum += ModularFactorial(p - k, p);
        return NormalMod(sum, p);
    }

    private static long ModularFactorial(int n, int p)
    {
        long product = 1;
        while (n > 1) product *= NormalMod(n--, p);
        return NormalMod(product, p);
    }

    private static long NormalMod(long n, int d)
    {
        return (n % d + d) % d;
    }

}

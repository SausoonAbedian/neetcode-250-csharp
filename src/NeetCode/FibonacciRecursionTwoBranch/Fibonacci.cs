// NeetCode: Recursion (Two Branch) - Fibonacci
// Run the tests: .\check.ps1 FibonacciRecursionTwoBranch
//
// Return the n-th Fibonacci number. FibonacciSeries is iterative;
// FibonacciSeriesRecursive uses recursion with two recursive calls.
//   Base case:      n = 0 or 1  ->  n
//   Recursive case: fib(n) = fib(n - 1) + fib(n - 2)
namespace FibonacciRecursionTwoBranch;

public class Fibonacci
{
    public static int FibonacciSeries(int n)
    {
        if (n <= 1)
            return n;

        var tmp = 1;
        var fib1 = 0;
        var fib2 = 1;

        for (var i = 2; i <= n; i++)
        {
            tmp = fib1 + fib2;
            fib1 = fib2;
            fib2 = tmp;
        }

        return tmp;
    }

    public static int FibonacciSeriesRecursive(int n)
    {
        if (n < 2)
            return n;

        return FibonacciSeriesRecursive(n - 1) + FibonacciSeriesRecursive(n - 2);
    }
}

// NeetCode: Recursion (One Branch) - Factorial
// Run the tests: .\check.ps1 FactorialRecursionOneBranch
//
// Return n!. FactorialOfNumber is iterative; FactorialOfNumberRecursive uses
// recursion with a single recursive call.
//   Base case:      n = 0 or 1  ->  1
//   Recursive case: n! = n * (n - 1)!
namespace FactorialRecursionOneBranch;

public class Factorial
{
    public static int FactorialOfNumber(int n)
    {
        var a = 1;

        for (var i = n; i > 0; i--)
            a *= i;

        return a;
    }

    public static int FactorialOfNumberRecursive(int n)
    {
        if (n <= 1)
            return 1;

        return n * FactorialOfNumberRecursive(n - 1);
    }
}

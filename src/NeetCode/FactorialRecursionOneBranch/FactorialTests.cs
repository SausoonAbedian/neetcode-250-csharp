namespace FactorialRecursionOneBranch;

public class FactorialTests
{
    public static TheoryData<int, int> Cases => new()
    {
        { 0, 1 },
        { 1, 1 },
        { 2, 2 },
        { 3, 6 },
        { 5, 120 },
        { 10, 3628800 },
        { 12, 479001600 },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Iterative(int n, int expected)
    {
        Assert.Equal(expected, Factorial.FactorialOfNumber(n));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Recursive(int n, int expected)
    {
        Assert.Equal(expected, Factorial.FactorialOfNumberRecursive(n));
    }
}

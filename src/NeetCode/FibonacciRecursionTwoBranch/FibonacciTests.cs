namespace FibonacciRecursionTwoBranch;

public class FibonacciTests
{
    public static TheoryData<int, int> Cases => new()
    {
        { 0, 0 },
        { 1, 1 },
        { 2, 1 },
        { 3, 2 },
        { 5, 5 },
        { 10, 55 },
        { 20, 6765 },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Iterative(int n, int expected)
    {
        Assert.Equal(expected, Fibonacci.FibonacciSeries(n));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Recursive(int n, int expected)
    {
        Assert.Equal(expected, Fibonacci.FibonacciSeriesRecursive(n));
    }
}

namespace QuickSort;

public class SolutionTests
{
    private static List<Pair> Pairs(params (int Key, string Value)[] items) =>
        items.Select(p => new Pair(p.Key, p.Value)).ToList();

    private static void AssertSorted(
        (int Key, string Value)[] input,
        params (int Key, string Value)[] expected)
    {
        var actual = new Solution().QuickSort(Pairs(input));

        Assert.Equal(expected.ToList(), actual.Select(p => (p.Key, p.Value)).ToList());
    }

    [Fact]
    public void Example1()
    {
        AssertSorted(
            [(3, "cat"), (2, "dog"), (3, "bird")],
            (2, "dog"), (3, "bird"), (3, "cat"));
    }

    [Fact]
    public void Example2()
    {
        AssertSorted(
            [(5, "apple"), (9, "banana"), (9, "cherry"), (1, "date"), (9, "elderberry")],
            (1, "date"), (5, "apple"), (9, "elderberry"), (9, "cherry"), (9, "banana"));
    }

    [Fact]
    public void Empty()
    {
        AssertSorted([]);
    }

    [Fact]
    public void SinglePair()
    {
        AssertSorted([(7, "only")], (7, "only"));
    }

    [Fact]
    public void AlreadySorted()
    {
        AssertSorted(
            [(1, "a"), (2, "b"), (3, "c")],
            (1, "a"), (2, "b"), (3, "c"));
    }

    [Fact]
    public void ReverseSorted()
    {
        AssertSorted(
            [(4, "d"), (3, "c"), (2, "b"), (1, "a")],
            (1, "a"), (2, "b"), (3, "c"), (4, "d"));
    }

    [Fact]
    public void AllKeysEqual_LastElementPivotOrder()
    {
        AssertSorted(
            [(5, "p"), (5, "q"), (5, "r")],
            (5, "r"), (5, "p"), (5, "q"));
    }

    [Fact]
    public void NegativeKeys()
    {
        AssertSorted(
            [(0, "z"), (-5, "n"), (10, "t"), (-100, "m")],
            (-100, "m"), (-5, "n"), (0, "z"), (10, "t"));
    }
}

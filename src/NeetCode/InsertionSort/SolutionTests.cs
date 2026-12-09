namespace InsertionSort;

public class SolutionTests
{
    private static List<Pair> Pairs(params (int Key, string Value)[] items) =>
        items.Select(p => new Pair(p.Key, p.Value)).ToList();

    private static void AssertStates(
        (int Key, string Value)[] input,
        params (int Key, string Value)[][] expected)
    {
        var actual = new Solution().InsertionSort(Pairs(input));

        Assert.Equal(
            expected.Select(state => state.ToList()).ToList(),
            actual.Select(state => state.Select(p => (p.Key, p.Value)).ToList()).ToList());
    }

    [Fact]
    public void Example1()
    {
        AssertStates(
            [(5, "apple"), (2, "banana"), (9, "cherry")],
            [(5, "apple"), (2, "banana"), (9, "cherry")],
            [(2, "banana"), (5, "apple"), (9, "cherry")],
            [(2, "banana"), (5, "apple"), (9, "cherry")]);
    }

    [Fact]
    public void Example2_EqualKeysKeepOrder()
    {
        AssertStates(
            [(3, "cat"), (3, "bird"), (2, "dog")],
            [(3, "cat"), (3, "bird"), (2, "dog")],
            [(3, "cat"), (3, "bird"), (2, "dog")],
            [(2, "dog"), (3, "cat"), (3, "bird")]);
    }

    [Fact]
    public void Empty()
    {
        AssertStates([]);
    }

    [Fact]
    public void SinglePair()
    {
        AssertStates(
            [(7, "only")],
            [(7, "only")]);
    }

    [Fact]
    public void ReverseSorted()
    {
        AssertStates(
            [(3, "c"), (2, "b"), (1, "a")],
            [(3, "c"), (2, "b"), (1, "a")],
            [(2, "b"), (3, "c"), (1, "a")],
            [(1, "a"), (2, "b"), (3, "c")]);
    }

    [Fact]
    public void Stability_WithSeveralDuplicates()
    {
        AssertStates(
            [(2, "x"), (1, "a"), (2, "y"), (1, "b")],
            [(2, "x"), (1, "a"), (2, "y"), (1, "b")],
            [(1, "a"), (2, "x"), (2, "y"), (1, "b")],
            [(1, "a"), (2, "x"), (2, "y"), (1, "b")],
            [(1, "a"), (1, "b"), (2, "x"), (2, "y")]);
    }

    [Fact]
    public void NegativeKeys()
    {
        AssertStates(
            [(0, "z"), (-5, "n"), (10, "t")],
            [(0, "z"), (-5, "n"), (10, "t")],
            [(-5, "n"), (0, "z"), (10, "t")],
            [(-5, "n"), (0, "z"), (10, "t")]);
    }
}

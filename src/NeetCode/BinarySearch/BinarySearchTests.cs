namespace BinarySearch;

public class BinarySearchTests
{
    [Fact]
    public void FoundInMiddle()
    {
        Assert.Equal(2, Array.BinarySearch([1, 3, 5, 7, 9], 5));
    }

    [Fact]
    public void FoundAtStart()
    {
        Assert.Equal(0, Array.BinarySearch([1, 3, 5, 7, 9], 1));
    }

    [Fact]
    public void FoundAtEnd()
    {
        Assert.Equal(4, Array.BinarySearch([1, 3, 5, 7, 9], 9));
    }

    [Fact]
    public void NotFoundBetween()
    {
        Assert.Equal(-1, Array.BinarySearch([1, 3, 5, 7, 9], 4));
    }

    [Fact]
    public void NotFoundBelow()
    {
        Assert.Equal(-1, Array.BinarySearch([1, 3, 5, 7, 9], 0));
    }

    [Fact]
    public void NotFoundAbove()
    {
        Assert.Equal(-1, Array.BinarySearch([1, 3, 5, 7, 9], 10));
    }

    [Fact]
    public void Empty()
    {
        Assert.Equal(-1, Array.BinarySearch([], 1));
    }

    [Fact]
    public void SingleElementFound()
    {
        Assert.Equal(0, Array.BinarySearch([4], 4));
    }

    [Fact]
    public void SingleElementNotFound()
    {
        Assert.Equal(-1, Array.BinarySearch([4], 2));
    }

    [Fact]
    public void Negatives()
    {
        Assert.Equal(1, Array.BinarySearch([-10, -3, 0, 2, 8], -3));
    }
}

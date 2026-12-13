namespace BinarySearchRange;

public class BinarySearchRangeTests
{
    [Fact]
    public void FoundInWideRange()
    {
        Assert.Equal(10, Range.BinarySearch(0, 100));
    }

    [Fact]
    public void FoundWithNegativeLow()
    {
        Assert.Equal(10, Range.BinarySearch(-100, 100));
    }

    [Fact]
    public void FoundAtLow()
    {
        Assert.Equal(10, Range.BinarySearch(10, 50));
    }

    [Fact]
    public void FoundAtHigh()
    {
        Assert.Equal(10, Range.BinarySearch(0, 10));
    }

    [Fact]
    public void SingleValueFound()
    {
        Assert.Equal(10, Range.BinarySearch(10, 10));
    }

    [Fact]
    public void RangeTooSmall()
    {
        Assert.Equal(-1, Range.BinarySearch(0, 9));
    }

    [Fact]
    public void RangeTooBig()
    {
        Assert.Equal(-1, Range.BinarySearch(11, 20));
    }

    [Fact]
    public void EmptyRange()
    {
        Assert.Equal(-1, Range.BinarySearch(5, 4));
    }
}

namespace BucketSort;

public class BucketSortTests
{
    [Fact]
    public void Mixed()
    {
        Assert.Equal([0, 0, 1, 1, 2, 2], BucketSort.Sort([2, 0, 1, 2, 1, 0]));
    }

    [Fact]
    public void Empty()
    {
        Assert.Equal([], BucketSort.Sort([]));
    }

    [Fact]
    public void SingleElement()
    {
        Assert.Equal([1], BucketSort.Sort([1]));
    }

    [Fact]
    public void AllSame()
    {
        Assert.Equal([2, 2, 2], BucketSort.Sort([2, 2, 2]));
    }

    [Fact]
    public void MissingValue()
    {
        Assert.Equal([0, 0, 2, 2], BucketSort.Sort([2, 0, 2, 0]));
    }

    [Fact]
    public void AlreadySorted()
    {
        Assert.Equal([0, 1, 2], BucketSort.Sort([0, 1, 2]));
    }

    [Fact]
    public void ReverseSorted()
    {
        Assert.Equal([0, 1, 1, 2, 2], BucketSort.Sort([2, 2, 1, 1, 0]));
    }

    [Fact]
    public void SortsInPlace()
    {
        int[] arr = [1, 0, 2];
        var result = BucketSort.Sort(arr);
        Assert.Same(arr, result);
        Assert.Equal([0, 1, 2], arr);
    }
}

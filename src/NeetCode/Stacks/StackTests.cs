namespace Stacks;

public class StackTests
{
    [Fact]
    public void NewStack_IsEmpty()
    {
        var s = new Stack();
        Assert.Equal(0, s.Size());
    }

    [Fact]
    public void Push_IncreasesSize()
    {
        var s = new Stack();
        s.Push(1);
        s.Push(2);
        Assert.Equal(2, s.Size());
    }

    [Fact]
    public void Pop_ReturnsLastPushed_LIFO()
    {
        var s = new Stack();
        s.Push(1);
        s.Push(2);
        s.Push(3);
        Assert.Equal(3, s.Pop());
        Assert.Equal(2, s.Pop());
        Assert.Equal(1, s.Size());
        Assert.Equal(1, s.Pop());
        Assert.Equal(0, s.Size());
    }

    [Fact]
    public void Pop_OnEmpty_ReturnsMinusOne()
    {
        var s = new Stack();
        Assert.Equal(-1, s.Pop());
        s.Push(5);
        s.Pop();
        Assert.Equal(-1, s.Pop());
    }

    [Fact]
    public void PushAfterPop_Works()
    {
        var s = new Stack();
        s.Push(1);
        s.Pop();
        s.Push(7);
        Assert.Equal(1, s.Size());
        Assert.Equal(7, s.Pop());
    }
}

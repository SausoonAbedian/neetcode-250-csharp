namespace Queues;

public class DequeTests
{
    [Fact]
    public void Example1()
    {
        // ["isEmpty", "append", 10, "isEmpty", "appendLeft", 20, "popLeft", "pop", "pop", "append", 30, "pop", "isEmpty"]
        // [true, null, false, null, 20, 10, -1, null, 30, true]
        var d = new Deque();
        Assert.True(d.IsEmpty());
        d.Append(10);
        Assert.False(d.IsEmpty());
        d.AppendLeft(20);
        Assert.Equal(20, d.PopLeft());
        Assert.Equal(10, d.Pop());
        Assert.Equal(-1, d.Pop());
        d.Append(30);
        Assert.Equal(30, d.Pop());
        Assert.True(d.IsEmpty());
    }

    [Fact]
    public void NewDeque_IsEmpty()
    {
        Assert.True(new Deque().IsEmpty());
    }

    [Fact]
    public void PopAndPopLeft_OnEmpty_ReturnMinusOne()
    {
        var d = new Deque();
        Assert.Equal(-1, d.Pop());
        Assert.Equal(-1, d.PopLeft());
        Assert.True(d.IsEmpty());
    }

    [Fact]
    public void Append_ThenPopLeft_IsFifo()
    {
        var d = new Deque();
        d.Append(1);
        d.Append(2);
        d.Append(3);
        Assert.Equal(1, d.PopLeft());
        Assert.Equal(2, d.PopLeft());
        Assert.Equal(3, d.PopLeft());
        Assert.True(d.IsEmpty());
    }

    [Fact]
    public void Append_ThenPop_IsLifo()
    {
        var d = new Deque();
        d.Append(1);
        d.Append(2);
        d.Append(3);
        Assert.Equal(3, d.Pop());
        Assert.Equal(2, d.Pop());
        Assert.Equal(1, d.Pop());
    }

    [Fact]
    public void AppendLeft_ThenPop_IsFifoFromLeft()
    {
        var d = new Deque();
        d.AppendLeft(1);
        d.AppendLeft(2);
        d.AppendLeft(3);
        Assert.Equal(1, d.Pop());
        Assert.Equal(2, d.Pop());
        Assert.Equal(3, d.Pop());
    }

    [Fact]
    public void MixedOperations_KeepOrder()
    {
        var d = new Deque();
        d.Append(2);      // [2]
        d.AppendLeft(1);  // [1, 2]
        d.Append(3);      // [1, 2, 3]
        d.AppendLeft(0);  // [0, 1, 2, 3]
        Assert.Equal(0, d.PopLeft());
        Assert.Equal(3, d.Pop());
        Assert.Equal(1, d.PopLeft());
        Assert.Equal(2, d.Pop());
        Assert.True(d.IsEmpty());
    }

    [Fact]
    public void SingleElement_PopLeftThenPop()
    {
        var d = new Deque();
        d.AppendLeft(7);
        Assert.Equal(7, d.Pop());
        Assert.Equal(-1, d.PopLeft());
        d.Append(8);
        Assert.Equal(8, d.PopLeft());
        Assert.True(d.IsEmpty());
    }

    [Fact]
    public void ReusableAfterEmptied()
    {
        var d = new Deque();
        d.Append(1);
        d.Pop();
        d.AppendLeft(5);
        d.Append(6);
        Assert.False(d.IsEmpty());
        Assert.Equal(5, d.PopLeft());
        Assert.Equal(6, d.PopLeft());
        Assert.True(d.IsEmpty());
    }

    [Fact]
    public void NegativeAndZeroValues()
    {
        var d = new Deque();
        d.Append(0);
        d.Append(-5);
        Assert.Equal(-5, d.Pop());
        Assert.Equal(0, d.Pop());
    }
}

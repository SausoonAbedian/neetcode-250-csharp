namespace Queues;

public class DequeTests
{
    [Fact]
    public void Example1()
    {
        // ["isEmpty", "append", 10, "isEmpty", "appendLeft", 20, "popLeft", "pop", "pop", "append", 30, "pop", "isEmpty"]
        // [true, null, false, null, 20, 10, -1, null, 30, true]
        var d = new Deque();
        Assert.True(d.isEmpty());
        d.append(10);
        Assert.False(d.isEmpty());
        d.appendleft(20);
        Assert.Equal(20, d.popleft());
        Assert.Equal(10, d.pop());
        Assert.Equal(-1, d.pop());
        d.append(30);
        Assert.Equal(30, d.pop());
        Assert.True(d.isEmpty());
    }

    [Fact]
    public void NewDeque_IsEmpty()
    {
        Assert.True(new Deque().isEmpty());
    }

    [Fact]
    public void PopAndPopLeft_OnEmpty_ReturnMinusOne()
    {
        var d = new Deque();
        Assert.Equal(-1, d.pop());
        Assert.Equal(-1, d.popleft());
        Assert.True(d.isEmpty());
    }

    [Fact]
    public void Append_ThenPopLeft_IsFifo()
    {
        var d = new Deque();
        d.append(1);
        d.append(2);
        d.append(3);
        Assert.Equal(1, d.popleft());
        Assert.Equal(2, d.popleft());
        Assert.Equal(3, d.popleft());
        Assert.True(d.isEmpty());
    }

    [Fact]
    public void Append_ThenPop_IsLifo()
    {
        var d = new Deque();
        d.append(1);
        d.append(2);
        d.append(3);
        Assert.Equal(3, d.pop());
        Assert.Equal(2, d.pop());
        Assert.Equal(1, d.pop());
    }

    [Fact]
    public void AppendLeft_ThenPop_IsFifoFromLeft()
    {
        var d = new Deque();
        d.appendleft(1);
        d.appendleft(2);
        d.appendleft(3);
        Assert.Equal(1, d.pop());
        Assert.Equal(2, d.pop());
        Assert.Equal(3, d.pop());
    }

    [Fact]
    public void MixedOperations_KeepOrder()
    {
        var d = new Deque();
        d.append(2);      // [2]
        d.appendleft(1);  // [1, 2]
        d.append(3);      // [1, 2, 3]
        d.appendleft(0);  // [0, 1, 2, 3]
        Assert.Equal(0, d.popleft());
        Assert.Equal(3, d.pop());
        Assert.Equal(1, d.popleft());
        Assert.Equal(2, d.pop());
        Assert.True(d.isEmpty());
    }

    [Fact]
    public void SingleElement_PopLeftThenPop()
    {
        var d = new Deque();
        d.appendleft(7);
        Assert.Equal(7, d.pop());
        Assert.Equal(-1, d.popleft());
        d.append(8);
        Assert.Equal(8, d.popleft());
        Assert.True(d.isEmpty());
    }

    [Fact]
    public void ReusableAfterEmptied()
    {
        var d = new Deque();
        d.append(1);
        d.pop();
        d.appendleft(5);
        d.append(6);
        Assert.False(d.isEmpty());
        Assert.Equal(5, d.popleft());
        Assert.Equal(6, d.popleft());
        Assert.True(d.isEmpty());
    }

    [Fact]
    public void NegativeAndZeroValues()
    {
        var d = new Deque();
        d.append(0);
        d.append(-5);
        Assert.Equal(-5, d.pop());
        Assert.Equal(0, d.pop());
    }
}

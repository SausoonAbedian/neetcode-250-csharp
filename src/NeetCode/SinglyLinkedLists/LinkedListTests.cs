namespace SinglyLinkedLists;

public class LinkedListTests
{
    // ---------- Examples ----------
    [Fact]
    public void Example1()
    {
        var list = new LinkedList();
        list.InsertHead(1);
        list.InsertTail(2);
        list.InsertHead(0);
        Assert.True(list.Remove(1));
        Assert.Equal([0, 2], list.GetValues());
    }

    [Fact]
    public void Example2()
    {
        var list = new LinkedList();
        list.InsertHead(1);
        list.InsertHead(2);
        Assert.Equal(-1, list.Get(5));
    }

    // ---------- Edge cases ----------
    [Fact]
    public void NewList_IsEmpty()
    {
        var list = new LinkedList();
        Assert.Empty(list.GetValues());
        Assert.Equal(-1, list.Get(0));
        Assert.False(list.Remove(0));
    }

    [Fact]
    public void Get_ReturnsValuesByIndex()
    {
        var list = new LinkedList();
        list.InsertTail(10);
        list.InsertTail(20);
        list.InsertHead(5);
        Assert.Equal(5, list.Get(0));
        Assert.Equal(10, list.Get(1));
        Assert.Equal(20, list.Get(2));
        Assert.Equal(-1, list.Get(3));
    }

    [Fact]
    public void InsertTail_OnEmpty_ThenInsertHead()
    {
        var list = new LinkedList();
        list.InsertTail(1);
        list.InsertHead(0);
        list.InsertTail(2);
        Assert.Equal([0, 1, 2], list.GetValues());
    }

    [Fact]
    public void Remove_Head()
    {
        var list = new LinkedList();
        list.InsertTail(1);
        list.InsertTail(2);
        Assert.True(list.Remove(0));
        Assert.Equal([2], list.GetValues());
        Assert.Equal(2, list.Get(0));
    }

    [Fact]
    public void Remove_Tail_ThenInsertTail()
    {
        var list = new LinkedList();
        list.InsertTail(1);
        list.InsertTail(2);
        list.InsertTail(3);
        Assert.True(list.Remove(2));
        list.InsertTail(4);
        Assert.Equal([1, 2, 4], list.GetValues());
    }

    [Fact]
    public void Remove_OnlyNode_ThenReuse()
    {
        var list = new LinkedList();
        list.InsertHead(7);
        Assert.True(list.Remove(0));
        Assert.Empty(list.GetValues());
        list.InsertTail(8);
        list.InsertHead(6);
        Assert.Equal([6, 8], list.GetValues());
    }

    [Fact]
    public void Remove_OutOfBounds_ReturnsFalse_AndKeepsList()
    {
        var list = new LinkedList();
        list.InsertTail(1);
        list.InsertTail(2);
        Assert.False(list.Remove(2));
        Assert.Equal([1, 2], list.GetValues());
    }
}

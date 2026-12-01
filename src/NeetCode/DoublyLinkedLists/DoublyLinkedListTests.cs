namespace DoublyLinkedLists;

public class DoublyLinkedListTests
{
    // Captures what Print() writes to the console.
    private static string PrintToString(DoublyLinkedList list)
    {
        var original = Console.Out;
        var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            list.Print();
        }
        finally
        {
            Console.SetOut(original);
        }
        return writer.ToString();
    }

    private static string Expected(params int[] values)
    {
        var sb = new StringBuilder();
        foreach (var v in values)
            sb.AppendLine(v + " -> ");
        sb.AppendLine("");
        return sb.ToString();
    }

    [Fact]
    public void NewList_PrintsNothing()
    {
        var list = new DoublyLinkedList();
        Assert.Equal(Expected(), PrintToString(list));
    }

    [Fact]
    public void InsertFront_AddsToFront()
    {
        var list = new DoublyLinkedList();
        list.InsertFront(1);
        list.InsertFront(2);
        list.InsertFront(3);
        Assert.Equal(Expected(3, 2, 1), PrintToString(list));
    }

    [Fact]
    public void InsertEnd_AddsToEnd()
    {
        var list = new DoublyLinkedList();
        list.InsertEnd(1);
        list.InsertEnd(2);
        list.InsertEnd(3);
        Assert.Equal(Expected(1, 2, 3), PrintToString(list));
    }

    [Fact]
    public void MixedInserts_KeepOrder()
    {
        var list = new DoublyLinkedList();
        list.InsertEnd(2);
        list.InsertFront(1);
        list.InsertEnd(3);
        list.InsertFront(0);
        Assert.Equal(Expected(0, 1, 2, 3), PrintToString(list));
    }

    [Fact]
    public void RemoveFront_RemovesFirst()
    {
        var list = new DoublyLinkedList();
        list.InsertEnd(1);
        list.InsertEnd(2);
        list.InsertEnd(3);
        list.RemoveFront();
        Assert.Equal(Expected(2, 3), PrintToString(list));
    }

    [Fact]
    public void RemoveEnd_RemovesLast()
    {
        var list = new DoublyLinkedList();
        list.InsertEnd(1);
        list.InsertEnd(2);
        list.InsertEnd(3);
        list.RemoveEnd();
        Assert.Equal(Expected(1, 2), PrintToString(list));
    }

    [Fact]
    public void RemoveOnlyNode_LeavesEmptyList()
    {
        var list = new DoublyLinkedList();
        list.InsertFront(7);
        list.RemoveFront();
        Assert.Equal(Expected(), PrintToString(list));

        list.InsertEnd(8);
        list.RemoveEnd();
        Assert.Equal(Expected(), PrintToString(list));
    }

    [Fact]
    public void RemoveThenInsert_LinksStayConsistent()
    {
        var list = new DoublyLinkedList();
        list.InsertEnd(1);
        list.InsertEnd(2);
        list.RemoveEnd();
        list.InsertEnd(3);
        list.RemoveFront();
        list.InsertFront(0);
        Assert.Equal(Expected(0, 3), PrintToString(list));
    }
}

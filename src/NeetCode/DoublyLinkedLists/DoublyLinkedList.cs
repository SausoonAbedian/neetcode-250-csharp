// NeetCode: Doubly Linked Lists
// Run the tests: .\check.ps1 DoublyLinkedLists
namespace DoublyLinkedLists;

public class DoublyLinkedListNode
{
    public DoublyLinkedListNode(int val)
    {
        Value = val;
    }

    public int Value { get; set; }
    public DoublyLinkedListNode Next { get; set; }
    public DoublyLinkedListNode Prev { get; set; }
}

// Implementation for Doubly Linked List
public class DoublyLinkedList
{
    DoublyLinkedListNode _head;
    DoublyLinkedListNode _tail;

    public DoublyLinkedList()
    {
        _head = new DoublyLinkedListNode(-9999);
        _tail = new DoublyLinkedListNode(-9999);
        _head.Next = _tail;
        _tail.Prev = _head;
    }

    public void InsertFront(int val)
    {
        var node = new DoublyLinkedListNode(val);

        node.Next = _head.Next;
        node.Prev = _head.Next.Prev;
        _head.Next.Prev = node;
        _head.Next = node;
    }

    public void InsertEnd(int val)
    {
        var node = new DoublyLinkedListNode(val);

        node.Next = _tail.Prev.Next;
        node.Prev = _tail.Prev;
        _tail.Prev.Next = node;
        _tail.Prev = node;
    }

    public void RemoveFront()
    {
        if (_head.Next == _tail)
            return;

        _head.Next.Next.Prev = _head;
        _head.Next = _head.Next.Next;
    }

    public void RemoveEnd()
    {
        if (_tail.Prev == _head)
            return;

        _tail.Prev.Prev.Next = _tail;
        _tail.Prev = _tail.Prev.Prev;
    }

    // Writes each value as "<value> -> " on its own line, then an empty line.
    public void Print()
    {
        var curr = _head.Next;

        while (curr != _tail)
        {
            Console.WriteLine(curr.Value + " -> ");
            curr = curr.Next;
        }

        Console.WriteLine();
    }
}

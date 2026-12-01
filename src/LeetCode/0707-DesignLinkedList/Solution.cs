// 707. Design Linked List (Medium)
// https://leetcode.com/problems/design-linked-list/
// Run the tests: .\check.ps1 707
namespace LC0707_DesignLinkedList;

public class DoublyLinkedListNode
{
    public int Value { get; set; }
    public DoublyLinkedListNode Next { get; set; }
    public DoublyLinkedListNode Prev { get; set; }

    public DoublyLinkedListNode(int value = 0, DoublyLinkedListNode next = null, DoublyLinkedListNode prev = null)
    {
        Value = value;
        Next = next;
        Prev = prev;
    }
}

// Do not use the built-in LinkedList<T> / List<T>.
public class MyLinkedList
{
    private DoublyLinkedListNode _head;
    private DoublyLinkedListNode _tail;
    private int count;

    public MyLinkedList()
    {
        _head = new DoublyLinkedListNode(-9999);
        _tail = new DoublyLinkedListNode(-9999);

        _head.Next = _tail;
        _tail.Prev = _head;

        count = 0;
    }

    public int Get(int index)
    {
        var curr = _head.Next;

        while (curr != _tail && index > 0)
        {
            curr = curr.Next;
            index--;
        }

        if (index != 0 || curr == _tail)
            return -1;

        return curr.Value;
    }

    public void AddAtHead(int val)
    {
        var node = new DoublyLinkedListNode(val);

        node.Next = _head.Next;
        node.Prev = _head.Next.Prev;
        _head.Next.Prev = node;
        _head.Next = node;
        count++;
    }

    public void AddAtTail(int val)
    {
        var node = new DoublyLinkedListNode(val);

        node.Next = _tail.Prev.Next;
        node.Prev = _tail.Prev;
        _tail.Prev.Next = node;
        _tail.Prev = node;
        count++;
    }

    public void AddAtIndex(int index, int val)
    {
        if (index == 0)
        {
            AddAtHead(val);
            return;
        }

        if (index == count)
        {
            AddAtTail(val);
            return;
        }

        if (index > count)
            return;

        var curr = _head.Next;

        while (index > 0)
        {
            curr = curr.Next;
            index--;
        }

        var node = new DoublyLinkedListNode(val);

        node.Next = curr.Prev.Next;
        node.Prev = curr.Prev;
        curr.Prev.Next = node;
        curr.Prev = node;
        count++;
    }

    public void DeleteAtIndex(int index)
    {
        var curr = _head.Next;

        while (curr != _tail && index > 0)
        {
            curr = curr.Next;
            index--;
        }

        if (index != 0 || curr == _tail)
            return;

        curr.Prev.Next = curr.Next;
        curr.Next.Prev = curr.Prev;
        count--;
    }
}

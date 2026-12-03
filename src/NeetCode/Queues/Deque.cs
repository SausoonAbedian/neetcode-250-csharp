// NeetCode: Queues (Design Double-ended Queue)
// https://neetcode.io/problems/queue/question
// Run the tests: .\check.ps1 Queues
//
// Implement a double-ended queue (deque) of integers:
//   Deque()              initializes an empty deque.
//   bool IsEmpty()       true if the deque is empty, otherwise false.
//   void Append(int v)   inserts v at the end (right side).
//   void AppendLeft(int v) inserts v at the front (left side).
//   int Pop()            removes and returns the element at the end; -1 if empty.
//   int PopLeft()        removes and returns the element at the front; -1 if empty.
//
// Every operation should run in O(1) time.
namespace Queues;

public class DoublyLinkedListNode
{
    public DoublyLinkedListNode(int val = 0, DoublyLinkedListNode next = null, DoublyLinkedListNode prev = null)
    {
        Value = val;
        Next = next;
        Prev = prev;
    }

    public int Value { get; set; }
    public DoublyLinkedListNode Next { get; set; }
    public DoublyLinkedListNode Prev { get; set; }
}

public class Deque
{
    private DoublyLinkedListNode _head;
    private DoublyLinkedListNode _tail;

    public Deque()
    {
        _head = new DoublyLinkedListNode();
        _tail = new DoublyLinkedListNode();

        _head.Next = _tail;
        _tail.Prev = _head;
    }

    public bool IsEmpty()
    {
        return _head.Next == _tail;
    }

    public void Append(int value)
    {
        var node = new DoublyLinkedListNode(value);

        node.Next = _tail;
        node.Prev = _tail.Prev;
        _tail.Prev.Next = node;
        _tail.Prev = node;
    }

    public void AppendLeft(int value)
    {
        var node = new DoublyLinkedListNode(value);

        node.Next = _head.Next;
        node.Prev = _head;
        _head.Next.Prev = node;
        _head.Next = node;
    }

    public int Pop()
    {
        var curr = -1;

        if (IsEmpty())
            return curr;
        
        curr = _tail.Prev.Value;

        _tail.Prev.Prev.Next = _tail;
        _tail.Prev = _tail.Prev.Prev;

        return curr;
    }

    public int PopLeft()
    {
        var curr = -1;

        if (IsEmpty())
            return curr;

        curr = _head.Next.Value;

        _head.Next.Next.Prev = _head;
        _head.Next = _head.Next.Next;

        return curr;
    }
}

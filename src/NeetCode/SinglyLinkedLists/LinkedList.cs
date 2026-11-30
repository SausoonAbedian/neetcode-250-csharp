// NeetCode: Design Singly Linked List
// https://neetcode.io/problems/singlyLinkedList/question
// Run the tests: .\check.ps1 SinglyLinkedLists
namespace SinglyLinkedLists;

public class LinkedListNode
{
    public LinkedListNode(int val = 0, LinkedListNode next = null)
    {
        Value = val;
        Next = next;
    }

    public int Value { get; set; }
    public LinkedListNode Next { get; set; }
}

// Design a singly linked list. Indexes are 0-based and never negative.
public class LinkedList
{
    private LinkedListNode head;

    public LinkedList()
    {
        head = new LinkedListNode();
    }

    // Return the value of the ith node, or -1 if i is out of bounds.
    public int Get(int index)
    {
        if (head.Next == null)
            return -1;

        var curr = head.Next;

        while (curr != null && index > 0)
        {
            curr = curr.Next;
            index--;
        }

        if (curr != null)
            return curr.Value;

        return -1;
    }

    // Insert a node with val at the head of the list.
    public void InsertHead(int val)
    {
        var node = new LinkedListNode(val);
        node.Next = head.Next;
        head.Next = node;
    }

    // Insert a node with val at the tail of the list.
    public void InsertTail(int val)
    {
        var curr = head;

        while (curr.Next != null)
            curr = curr.Next;

        var node = new LinkedListNode(val);
        curr.Next = node;
    }

    // Remove the ith node. Return false if i is out of bounds, otherwise true.
    public bool Remove(int index)
    {
        if (head.Next == null)
            return false;

        var curr = head;

        while (curr.Next != null && index > 0)
        {
            curr = curr.Next;
            index--;
        }

        if (curr.Next == null) return false;

        curr.Next = curr.Next.Next;
        return true;
    }

    // Return all values in the list, ordered from head to tail.
    public List<int> GetValues()
    {
        var res = new List<int>();

        if (head.Next == null)
            return res;

        var curr = head.Next;

        while (curr != null)
        {
            res.Add(curr.Value);
            curr = curr.Next;
        }

        return res;
    }
}

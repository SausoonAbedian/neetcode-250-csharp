// 1472. Design Browser History (Medium)
// https://leetcode.com/problems/design-browser-history/
// Run the tests: .\check.ps1 1472
namespace LC1472_DesignBrowserHistory;

public class DoublyLinkedListNode
{
    public string Value { get; set; }
    public DoublyLinkedListNode Next { get; set; }
    public DoublyLinkedListNode Prev { get; set; }

    public DoublyLinkedListNode(string value = "", DoublyLinkedListNode next = null, DoublyLinkedListNode prev = null)
    {
        Value = value;
        Next = next;
        Prev = prev;
    }
}

public class BrowserHistory
{
    private DoublyLinkedListNode _head;
    private DoublyLinkedListNode _tail;
    private DoublyLinkedListNode _curr;

    public BrowserHistory(string homepage)
    {
        _head = new DoublyLinkedListNode();
        _tail = new DoublyLinkedListNode();
        _curr = new DoublyLinkedListNode(homepage);

        _head.Next = _curr;
        _curr.Next = _tail;
        _tail.Prev = _curr;
        _curr.Prev = _head;
    }

    public void Visit(string url)
    {
        var node = new DoublyLinkedListNode(url);

        node.Next = _tail;
        node.Prev = _curr;
        _curr.Next = node;
        _tail.Prev = node;
        _curr = node;
    }

    public string Back(int steps)
    {
        while (_curr.Prev != _head && steps > 0)
        {
            _curr = _curr.Prev;
            steps--;
        }
        
        return _curr.Value;
    }

    public string Forward(int steps)
    {
        while (_curr.Next != _tail && steps > 0)
        {
            _curr = _curr.Next;
            steps--;
        }

        return _curr.Value;
    }
}

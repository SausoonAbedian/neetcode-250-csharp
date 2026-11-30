// 206. Reverse Linked List (Easy)
// https://leetcode.com/problems/reverse-linked-list/
// Run the tests: .\check.ps1 206
using System.Xml.Linq;

namespace LC0206_ReverseLinkedList;

/**
 * ListNode is defined in ListNode.cs:  public int val; public ListNode next;
 */
public class Solution
{
    public ListNode ReverseList(ListNode head)
    {
        if (head == null || head.next == null)
            return head;

        var newHead = ReverseList(head.next);
        head.next.next = head;
        head.next = null;

        return newHead;
    }
}

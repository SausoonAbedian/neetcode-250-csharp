// 206. Reverse Linked List (Easy)
// https://leetcode.com/problems/reverse-linked-list/
// Run the tests: .\check.ps1 206

namespace LC0206_ReverseLinkedList;

/**
 * ListNode is defined in ListNode.cs:  public int val; public ListNode next;
 */
public class Solution
{
    public ListNode ReverseList(ListNode head)
    {
        ListNode prev = null;
        var curr = head;

        while (curr != null)
        {
            var next = curr.next;
            curr.next = prev;
            prev = curr;
            curr = next;
        }

        return prev;
    }
}

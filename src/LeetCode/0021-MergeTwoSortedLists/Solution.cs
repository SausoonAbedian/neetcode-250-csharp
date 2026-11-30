// 21. Merge Two Sorted Lists (Easy)
// https://leetcode.com/problems/merge-two-sorted-lists/
// Run the tests: .\check.ps1 21
namespace LC0021_MergeTwoSortedLists;

public class Solution
{
    public ListNode MergeTwoLists(ListNode list1, ListNode list2)
    {
        var head = new ListNode();
        var curr = head;

        while (list1 != null && list2 != null)
        {
            if (list1.val < list2.val)
            {
                curr.next = new ListNode(list1.val);
                list1 = list1.next;
            }
            else
            {
                curr.next = new ListNode(list2.val);
                list2 = list2.next;
            }

            curr = curr.next;
        }

        curr.next = list1 ?? list2;

        return head.next;
    }
}

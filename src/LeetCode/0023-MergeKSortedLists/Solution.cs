// 23. Merge K Sorted Lists (Hard)
// https://leetcode.com/problems/merge-k-sorted-lists/
// Run the tests: .\check.ps1 23
namespace LC0023_MergeKSortedLists;

public class Solution
{
    public ListNode MergeKLists(ListNode[] lists)
    {
        return MergeKLists(lists, 0, lists.Length - 1);
    }

    private static ListNode MergeKLists(ListNode[] lists, int l, int r)
    {
        if (lists.Length == 0)
            return null;

        if (r <= l)
            return lists[l];

        var result = new ListNode[2];
        var m = (l + r) / 2;

        result[0] = MergeKLists(lists, l, m);
        result[1] = MergeKLists(lists, m + 1, r);

        return Merge(result[0], result[1]);
    }

    private static ListNode Merge(ListNode left, ListNode right)
    {
        var result = new ListNode();
        var curr = result;

        while (left != null && right != null)
        {
            if (right.val < left.val)
            {
                curr.next = new ListNode(right.val);
                right = right.next;
            }
            else
            {
                curr.next = new ListNode(left.val);
                left = left.next;
            }

            curr = curr.next;
        }

        while (left != null)
        {
            curr.next = new ListNode(left.val);
            left = left.next;
            curr = curr.next;
        }

        while (right != null)
        {
            curr.next = new ListNode(right.val);
            right = right.next;
            curr = curr.next;
        }

        return result.next;
    }
}

// 230. Kth Smallest Element In a Bst (Medium)
// https://leetcode.com/problems/kth-smallest-element-in-a-bst/
// Run the tests: .\check.ps1 230
namespace LC0230_KthSmallestElementInABst;

// k is 1-indexed.
public class Solution
{
    public int KthSmallest(TreeNode root, int k)
    {
        return KthSmallest(root, ref k);
    }

    private int KthSmallest(TreeNode root, ref int k)
    {
        if (root == null) return 0;

        var left = KthSmallest(root.left, ref k);
        if (k == 0) return left;
        k--;
        if (k == 0) return root.val;
        var right = KthSmallest(root.right, ref k);
        if (k == 0) return right;

        return 0;
    }
}

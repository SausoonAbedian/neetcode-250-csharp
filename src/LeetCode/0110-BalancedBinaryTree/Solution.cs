// 110. Balanced Binary Tree (Easy)
// https://leetcode.com/problems/balanced-binary-tree/
// Run the tests: .\check.ps1 110
namespace LC0110_BalancedBinaryTree;

public class Solution
{
    public bool IsBalanced(TreeNode root)
    {
        return Dfs(root) != -1;
    }

    private int Dfs(TreeNode root)
    {
        if (root == null) return 0;

        var left = Dfs(root.left);
        if (left == -1) return -1;

        var right = Dfs(root.right);
        if (right == -1) return -1;

        if (Math.Abs(left - right) > 1) return -1;

        return 1 + Math.Max(left, right);
    }
}
// 94. Binary Tree Inorder Traversal (Easy)
// https://leetcode.com/problems/binary-tree-inorder-traversal/
// Run the tests: .\check.ps1 94
namespace LC0094_InorderTraversal;

/**
 * TreeNode is defined in TreeNode.cs:  public int val; public TreeNode left; public TreeNode right;
 * Follow up: iterative solution.
 */
public class Solution
{
    public IList<int> InorderTraversal(TreeNode root)
    {
        var result = new List<int>();
        Dfs(root, result);
        return result;
    }

    private void Dfs(TreeNode root, List<int> result)
    {
        if (root == null)
            return;

        Dfs(root.left, result);
        result.Add(root.val);
        Dfs(root.right, result);
    }
}

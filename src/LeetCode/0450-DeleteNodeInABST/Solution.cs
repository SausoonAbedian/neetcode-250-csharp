// 450. Delete Node in a BST (Medium)
// https://leetcode.com/problems/delete-node-in-a-bst/
// Run the tests: .\check.ps1 450
namespace LC0450_DeleteNodeInABST;

// Any valid BST after deletion is accepted.
public class Solution
{
    public TreeNode DeleteNode(TreeNode root, int key)
    {
        if (root == null)
            return null;

        if (key < root.val)
            root.left = DeleteNode(root.left, key);
        else if (key > root.val)
            root.right = DeleteNode(root.right, key);
        else
        {
            if (root.left == null)
                return root.right;
            else if (root.right == null)
                return root.left;
            else
            {
                var min = FindMinNode(root.right);
                root.val = min.val;
                root.right = DeleteNode(root.right, min.val);
            }
        }

        return root;
    }

    private TreeNode FindMinNode(TreeNode root)
    {
        var curr = root;

        while (curr != null && curr.left != null)
            curr = curr.left;

        return curr;
    }
}

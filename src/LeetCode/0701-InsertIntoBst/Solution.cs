// 701. Insert into a Binary Search Tree (Medium)
// https://leetcode.com/problems/insert-into-a-binary-search-tree/
// Run the tests: .\check.ps1 701
namespace LC0701_InsertIntoBst;

// Any valid BST after insertion is accepted.
public class Solution
{
    public TreeNode InsertIntoBST(TreeNode root, int val)
    {
        if (root == null)
            return new TreeNode(val);

        if (val < root.val)
            root.left = InsertIntoBST(root.left, val);
        else if (val > root.val)
            root.right = InsertIntoBST(root.right, val);

        return root;
    }
}

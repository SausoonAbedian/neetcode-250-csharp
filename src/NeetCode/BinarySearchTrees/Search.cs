// NeetCode: Binary Search Trees
// Run the tests: .\check.ps1 BinarySearchTrees
using BinaryTrees;

namespace BinarySearchTrees;

public class Search
{
    public bool SearchRecursive(TreeNode root, int target)
    {
        if (root == null)
            return false;

        if (target < root.Value)
            return SearchRecursive(root.Left, target);
        else if (target > root.Value)
            return SearchRecursive(root.Right, target);
        else
            return true;
    }

    public bool SearchIterative(TreeNode root, int target)
    {
        while (root != null)
        {
            if (target < root.Value)
                root = root.Left;
            else if (target > root.Value)
                root = root.Right;
            else
                return true;
        }

        return false;
    }
}

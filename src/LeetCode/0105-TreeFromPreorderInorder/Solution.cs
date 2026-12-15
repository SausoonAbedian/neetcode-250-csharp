// 105. Construct Binary Tree From Preorder And Inorder Traversal (Medium)
// https://leetcode.com/problems/construct-binary-tree-from-preorder-and-inorder-traversal/
// Run the tests: .\check.ps1 105
namespace LC0105_TreeFromPreorderInorder;

// Values are unique.
public class Solution
{
    int _preIdx = 0;
    Dictionary<int, int> _inOrderRev = new Dictionary<int, int>();

    public TreeNode BuildTree(int[] preorder, int[] inorder)
    {
        for (int i = 0; i < inorder.Length; i++)
            _inOrderRev[inorder[i]] = i;

        return Build(preorder, 0, inorder.Length - 1);
    }

    private TreeNode Build(int[] preorder, int low, int high)
    {
        if (low > high) return null;

        var rootVal = preorder[_preIdx++];
        var root = new TreeNode(rootVal);

        var mid = _inOrderRev[rootVal];

        root.left = Build(preorder, low, mid - 1);
        root.right = Build(preorder, mid + 1, high);

        return root;
    }
}

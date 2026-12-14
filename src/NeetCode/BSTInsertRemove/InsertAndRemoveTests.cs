using BinaryTrees;

namespace BSTInsertRemove;

public class InsertAndRemoveTests
{
    //       4
    //     /   \
    //    2     6
    //   / \   / \
    //  1   3 5   7
    private static TreeNode SampleTree() =>
        new TreeNode(4,
            new TreeNode(2, new TreeNode(1, null, null), new TreeNode(3, null, null)),
            new TreeNode(6, new TreeNode(5, null, null), new TreeNode(7, null, null)));

    // In-order traversal of a BST yields its values in sorted order.
    private static List<int> InOrder(TreeNode root)
    {
        var values = new List<int>();
        void Walk(TreeNode node)
        {
            if (node == null) return;
            Walk(node.Left);
            values.Add(node.Value);
            Walk(node.Right);
        }
        Walk(root);
        return values;
    }

    // --- Insert ---

    [Fact]
    public void Insert_IntoEmptyTree_ReturnsNewRoot()
    {
        var root = new InsertAndRemove().Insert(null, 5);
        Assert.NotNull(root);
        Assert.Equal(5, root.Value);
        Assert.Null(root.Left);
        Assert.Null(root.Right);
    }

    [Fact]
    public void Insert_SmallerValue_GoesLeft()
    {
        var root = new InsertAndRemove().Insert(new TreeNode(5, null, null), 3);
        Assert.Equal(3, root.Left.Value);
        Assert.Null(root.Right);
    }

    [Fact]
    public void Insert_LargerValue_GoesRight()
    {
        var root = new InsertAndRemove().Insert(new TreeNode(5, null, null), 8);
        Assert.Equal(8, root.Right.Value);
        Assert.Null(root.Left);
    }

    [Fact]
    public void Insert_Sequence_BuildsValidBst()
    {
        var bst = new InsertAndRemove();
        TreeNode root = null;
        foreach (var v in new[] { 4, 2, 6, 1, 3, 5, 7 })
            root = bst.Insert(root, v);

        Assert.Equal(4, root.Value);
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, InOrder(root));
    }

    [Fact]
    public void Insert_KeepsSameRoot()
    {
        var root = SampleTree();
        Assert.Same(root, new InsertAndRemove().Insert(root, 8));
    }

    [Fact]
    public void Insert_Duplicate_IsIgnored()
    {
        var root = new InsertAndRemove().Insert(SampleTree(), 3);
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, InOrder(root));
    }

    // --- MinValueNode ---

    [Fact]
    public void MinValueNode_EmptyTree_ReturnsNull() =>
        Assert.Null(new InsertAndRemove().MinValueNode(null));

    [Fact]
    public void MinValueNode_SingleNode_ReturnsIt()
    {
        var node = new TreeNode(9, null, null);
        Assert.Same(node, new InsertAndRemove().MinValueNode(node));
    }

    [Fact]
    public void MinValueNode_ReturnsLeftmostNode() =>
        Assert.Equal(1, new InsertAndRemove().MinValueNode(SampleTree()).Value);

    [Fact]
    public void MinValueNode_OfRightSubtree_ReturnsInorderSuccessor() =>
        Assert.Equal(5, new InsertAndRemove().MinValueNode(SampleTree().Right).Value);

    // --- Remove ---

    [Fact]
    public void Remove_FromEmptyTree_ReturnsNull() =>
        Assert.Null(new InsertAndRemove().Remove(null, 1));

    [Fact]
    public void Remove_OnlyNode_ReturnsNull() =>
        Assert.Null(new InsertAndRemove().Remove(new TreeNode(1, null, null), 1));

    [Fact]
    public void Remove_MissingValue_LeavesTreeUnchanged()
    {
        var root = new InsertAndRemove().Remove(SampleTree(), 42);
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, InOrder(root));
    }

    [Fact]
    public void Remove_Leaf()
    {
        var root = new InsertAndRemove().Remove(SampleTree(), 1);
        Assert.Null(root.Left.Left);
        Assert.Equal(new[] { 2, 3, 4, 5, 6, 7 }, InOrder(root));
    }

    [Fact]
    public void Remove_NodeWithOnlyRightChild_PromotesChild()
    {
        // 5 -> right 8
        var root = new TreeNode(5, null, new TreeNode(8, null, null));
        var result = new InsertAndRemove().Remove(root, 5);
        Assert.Equal(8, result.Value);
    }

    [Fact]
    public void Remove_NodeWithOnlyLeftChild_PromotesChild()
    {
        // 5 -> left 2
        var root = new TreeNode(5, new TreeNode(2, null, null), null);
        var result = new InsertAndRemove().Remove(root, 5);
        Assert.Equal(2, result.Value);
    }

    [Fact]
    public void Remove_NodeWithTwoChildren_UsesInorderSuccessor()
    {
        var root = new InsertAndRemove().Remove(SampleTree(), 2);
        Assert.Equal(3, root.Left.Value);
        Assert.Equal(new[] { 1, 3, 4, 5, 6, 7 }, InOrder(root));
    }

    [Fact]
    public void Remove_Root_WithTwoChildren()
    {
        var root = new InsertAndRemove().Remove(SampleTree(), 4);
        Assert.Equal(5, root.Value);
        Assert.Equal(new[] { 1, 2, 3, 5, 6, 7 }, InOrder(root));
    }

    [Fact]
    public void Remove_EveryValue_EmptiesTree()
    {
        var bst = new InsertAndRemove();
        var root = SampleTree();
        foreach (var v in new[] { 4, 1, 7, 2, 6, 3, 5 })
            root = bst.Remove(root, v);
        Assert.Null(root);
    }
}

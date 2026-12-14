namespace BinaryTrees;

public class TreeNodeTests
{
    [Fact]
    public void Leaf_HasValueAndNoChildren()
    {
        var node = new TreeNode(5, null, null);
        Assert.Equal(5, node.Value);
        Assert.Null(node.Left);
        Assert.Null(node.Right);
    }

    [Fact]
    public void Constructor_LinksChildren()
    {
        var left = new TreeNode(1, null, null);
        var right = new TreeNode(3, null, null);
        var root = new TreeNode(2, left, right);
        Assert.Equal(2, root.Value);
        Assert.Same(left, root.Left);
        Assert.Same(right, root.Right);
    }

    [Fact]
    public void ThreeLevelTree_IsReachableFromRoot()
    {
        //       4
        //     /   \
        //    2     6
        //   / \
        //  1   3
        var root = new TreeNode(4,
            new TreeNode(2, new TreeNode(1, null, null), new TreeNode(3, null, null)),
            new TreeNode(6, null, null));
        Assert.Equal(1, root.Left.Left.Value);
        Assert.Equal(3, root.Left.Right.Value);
        Assert.Equal(6, root.Right.Value);
        Assert.Null(root.Right.Left);
    }
}

using BinaryTrees;

namespace DepthFirstSearch;

// The DFS methods print with Console.WriteLine, so each test redirects
// Console.Out into a StringWriter and compares the printed values.
public class DFSTests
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

    // 1
    //  \
    //   2
    //  /
    // 3
    private static TreeNode Lopsided() =>
        new TreeNode(1, null, new TreeNode(2, new TreeNode(3, null, null), null));

    private static int[] Capture(Action<TreeNode> traverse, TreeNode root)
    {
        var original = Console.Out;
        var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            traverse(root);
        }
        finally
        {
            Console.SetOut(original);
        }

        return writer.ToString()
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();
    }

    [Fact]
    public void InOrder_EmptyTree_PrintsNothing() =>
        Assert.Empty(Capture(new DFS().InOrder, null));

    [Fact]
    public void InOrder_SingleNode() =>
        Assert.Equal([5], Capture(new DFS().InOrder, new TreeNode(5, null, null)));

    [Fact]
    public void InOrder_Bst_PrintsSorted() =>
        Assert.Equal([1, 2, 3, 4, 5, 6, 7], Capture(new DFS().InOrder, SampleTree()));

    [Fact]
    public void InOrder_Lopsided() =>
        Assert.Equal([1, 3, 2], Capture(new DFS().InOrder, Lopsided()));

    [Fact]
    public void PreOrder_EmptyTree_PrintsNothing() =>
        Assert.Empty(Capture(new DFS().PreOrder, null));

    [Fact]
    public void PreOrder_SingleNode() =>
        Assert.Equal([5], Capture(new DFS().PreOrder, new TreeNode(5, null, null)));

    [Fact]
    public void PreOrder_RootFirst() =>
        Assert.Equal([4, 2, 1, 3, 6, 5, 7], Capture(new DFS().PreOrder, SampleTree()));

    [Fact]
    public void PreOrder_Lopsided() =>
        Assert.Equal([1, 2, 3], Capture(new DFS().PreOrder, Lopsided()));

    [Fact]
    public void PostOrder_EmptyTree_PrintsNothing() =>
        Assert.Empty(Capture(new DFS().PostOrder, null));

    [Fact]
    public void PostOrder_SingleNode() =>
        Assert.Equal([5], Capture(new DFS().PostOrder, new TreeNode(5, null, null)));

    [Fact]
    public void PostOrder_RootLast() =>
        Assert.Equal([1, 3, 2, 5, 7, 6, 4], Capture(new DFS().PostOrder, SampleTree()));

    [Fact]
    public void PostOrder_Lopsided() =>
        Assert.Equal([3, 2, 1], Capture(new DFS().PostOrder, Lopsided()));
}

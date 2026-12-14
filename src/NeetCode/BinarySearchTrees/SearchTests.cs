using BinaryTrees;

namespace BinarySearchTrees;

public class SearchTests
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

    // Every test runs once per implementation.
    public static TheoryData<string> Methods => new() { "Recursive", "Iterative" };

    private static bool Run(string method, TreeNode root, int target)
    {
        var search = new Search();
        return method == "Recursive"
            ? search.SearchRecursive(root, target)
            : search.SearchIterative(root, target);
    }

    [Theory]
    [MemberData(nameof(Methods))]
    public void EmptyTree_ReturnsFalse(string method) =>
        Assert.False(Run(method, null, 1));

    [Theory]
    [MemberData(nameof(Methods))]
    public void SingleNode_FindsOnlyItsValue(string method)
    {
        var root = new TreeNode(10, null, null);
        Assert.True(Run(method, root, 10));
        Assert.False(Run(method, root, 9));
        Assert.False(Run(method, root, 11));
    }

    [Theory]
    [MemberData(nameof(Methods))]
    public void Root_IsFound(string method) =>
        Assert.True(Run(method, SampleTree(), 4));

    [Theory]
    [MemberData(nameof(Methods))]
    public void EveryValue_IsFound(string method)
    {
        var root = SampleTree();
        for (var v = 1; v <= 7; v++)
            Assert.True(Run(method, root, v), $"expected to find {v}");
    }

    [Theory]
    [MemberData(nameof(Methods))]
    public void MissingValues_ReturnFalse(string method)
    {
        var root = SampleTree();
        foreach (var v in new[] { 0, 8, -5, 100 })
            Assert.False(Run(method, root, v), $"did not expect to find {v}");
    }

    [Theory]
    [MemberData(nameof(Methods))]
    public void SkewedTree_SearchesDeepNode(string method)
    {
        // 1 -> 2 -> 3 -> 4 -> 5 (all right children)
        TreeNode root = null;
        for (var v = 5; v >= 1; v--)
            root = new TreeNode(v, null, root);
        Assert.True(Run(method, root, 5));
        Assert.False(Run(method, root, 6));
    }
}

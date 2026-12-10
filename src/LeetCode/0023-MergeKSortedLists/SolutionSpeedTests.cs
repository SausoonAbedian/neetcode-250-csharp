// Hand-written speed tests (not generated; tools/gen.ps1 does not touch this file).
// LeetCode limits: k <= 10^4 lists, total nodes N <= 10^4.
// An O(N log k) solution finishes these in a few milliseconds; an O(k * N) one takes far longer.
using System.Diagnostics;

namespace LC0023_MergeKSortedLists;

public class SolutionSpeedTests
{
    private const int K = 10_000;
    private const int LimitMs = 100;

    private static (int[] Result, long Ms) Time(ListNode[] lists)
    {
        var sw = Stopwatch.StartNew();
        var head = new Solution().MergeKLists(lists);
        sw.Stop();
        return (ListNode.ToArray(head), sw.ElapsedMilliseconds);
    }

    // The NeetCode case that timed out: 10^4 lists, each holding a single 0.
    [Fact]
    public void TenThousandSingleZeros()
    {
        var lists = Enumerable.Range(0, K).Select(_ => ListNode.From(0)).ToArray();
        var (result, ms) = Time(lists);
        Assert.Equal(Enumerable.Repeat(0, K).ToArray(), result);
        Assert.True(ms < LimitMs, $"Took {ms} ms, limit {LimitMs} ms");
    }

    // 10^4 single-node lists in descending order: every new node goes to the front.
    [Fact]
    public void TenThousandSingleNodesDescending()
    {
        var lists = Enumerable.Range(0, K).Select(i => ListNode.From(K - 1 - i)).ToArray();
        var (result, ms) = Time(lists);
        Assert.Equal(Enumerable.Range(0, K).ToArray(), result);
        Assert.True(ms < LimitMs, $"Took {ms} ms, limit {LimitMs} ms");
    }
}

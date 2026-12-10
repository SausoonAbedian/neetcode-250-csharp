// NeetCode: Quick Sort
// https://neetcode.io/problems/quickSort/question
// Run the tests: .\check.ps1 QuickSort
//
// Sort a list of key-value pairs by key using Quick Sort and return the
// sorted list. Use the last element of each subarray as the pivot.
// Quick Sort is not stable: the judge expects the exact order of pairs
// with equal keys that this pivot rule produces.
// 0 <= pairs.Count <= 100.
namespace QuickSort;

public class Solution
{
    public List<Pair> QuickSort(List<Pair> pairs)
    {
        return QuickSort(pairs, 0, pairs.Count - 1);
    }

    private static List<Pair> QuickSort(List<Pair> pairs, int s, int e)
    {
        if (e - s + 1 <= 1)
            return pairs;

        var pivot = pairs[e].Key;
        var l = s;

        for (var r = l; r < e; r++)
        {
            if (pairs[r].Key >= pivot)
                continue;

            (pairs[r], pairs[l]) = (pairs[l], pairs[r]);
            l++;
        }

        (pairs[e], pairs[l]) = (pairs[l], pairs[e]);

        QuickSort(pairs, s, l - 1);
        QuickSort(pairs, l + 1, e);

        return pairs;
    }
}

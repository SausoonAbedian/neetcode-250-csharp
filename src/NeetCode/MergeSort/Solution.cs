// NeetCode: Merge Sort
// https://neetcode.io/problems/mergeSort/question
// Run the tests: .\check.ps1 MergeSort
//
// Sort a list of key-value pairs by key using Merge Sort and return the
// sorted list. Pairs with equal keys keep their relative order (the sort
// must be stable). 0 <= pairs.Count <= 100.
namespace MergeSort;

public class Solution
{
    public List<Pair> MergeSort(List<Pair> pairs)
    {
        return MergeSort(pairs, 0, pairs.Count - 1);
    }

    private static List<Pair> MergeSort(List<Pair> pairs, int start, int end)
    {
        if (end <= start) return pairs;

        var mid = (start + end) / 2;

        MergeSort(pairs, start, mid);
        MergeSort(pairs, mid + 1, end);

        Merge(pairs, start, end, mid);

        return pairs;
    }

    private static void Merge(List<Pair> pairs, int left, int right, int mid)
    {
        var leftSize = mid - left + 1;
        var rightSize = right - mid;

        var leftArr = new Pair[leftSize];
        var rightArr = new Pair[rightSize];

        for (var i = 0; i < leftSize; i++)
            leftArr[i] = pairs[i + left];

        for (var i = 0; i < rightSize; i++)
            rightArr[i] = pairs[i + mid + 1];

        var l = 0;
        var r = 0;
        var ptr = left;

        while (l < leftSize && r < rightSize)
        {
            if (leftArr[l].Key > rightArr[r].Key)
            {
                pairs[ptr] = rightArr[r];
                r++;
            }
            else
            {
                pairs[ptr] = leftArr[l];
                l++;
            }

            ptr++;
        }

        while (l < leftSize)
        {
            pairs[ptr] = leftArr[l];
            l++;
            ptr++;
        }

        while (r < rightSize)
        {
            pairs[ptr] = rightArr[r];
            r++;
            ptr++;
        }
    }
}
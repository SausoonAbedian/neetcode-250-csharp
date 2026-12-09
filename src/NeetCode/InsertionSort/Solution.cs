// NeetCode: Insertion Sort
// https://neetcode.io/problems/insertionSort/question
// Run the tests: .\check.ps1 InsertionSort
//
// Sort a list of key-value pairs by key using Insertion Sort and return the
// state of the list after each insertion (pairs.Count states in total; the
// first state is the list as given). Pairs with equal keys keep their
// relative order (the sort must be stable). 0 <= pairs.Count <= 100.
namespace InsertionSort;

public class Solution
{
    public List<List<Pair>> InsertionSort(List<Pair> pairs)
    {
        if (pairs.Count == 0)
            return new List<List<Pair>>();

        var result = new List<List<Pair>>();
        result.Add(Clone(pairs));

        for (var i = 1; i < pairs.Count; i++)
        {
            var j = i - 1;
            while (j >= 0 && pairs[j].Key > pairs[j + 1].Key)
            {
                (pairs[j + 1], pairs[j]) = (pairs[j], pairs[j + 1]);
                j--;
            }

            result.Add(Clone(pairs));
        }

        return result;
    }

    private static List<Pair> Clone(List<Pair> pairs) => pairs.Select(pair => new Pair(pair.Key, pair.Value)).ToList();
}

// NeetCode: Bucket Sort
// Run the tests: .\check.ps1 BucketSort
//
// Sort an array in place using Bucket Sort and return it.
// Assume arr only contains 0, 1 or 2.
namespace BucketSort;

public class BucketSort
{
    public static int[] Sort(int[] arr)
    {
        var items = new int[3];

        foreach (var item in arr)
            items[item]++; 
        
        var p = 0;

        for (var i = 0; i < items.Length; i++)
        {
            for (var j = 0; j < items[i]; j++)
            {
                arr[p] = i;
                p++;
            }
        }

        return arr;
    }
}

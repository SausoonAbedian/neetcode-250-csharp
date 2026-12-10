// 88. Merge Sorted Array (Easy)
// https://leetcode.com/problems/merge-sorted-array/
// Run the tests: .\check.ps1 88
namespace LC0088_MergeSortedArray;

// Merge nums2 into nums1 in place. nums1 has length m + n.
public class Solution
{
    public void Merge(int[] nums1, int m, int[] nums2, int n)
    {
        var res = new int[m + n];

        var l = 0;
        var r = 0;
        var p = 0;

        while (l < m && r < n)
        {
            if (nums2[r] < nums1[l])
            {
                res[p] = nums2[r];
                r++;
            }
            else
            {
                res[p] = nums1[l];
                l++;
            }

            p++;
        }

        while (l < m)
        {
            res[p] = nums1[l];
            l++;
            p++;
        }

        while (r < n)
        {
            res[p] = nums2[r];
            r++;
            p++;
        }

        for (var i = 0; i < nums1.Length; i++)
            nums1[i] = res[i];
    }
}

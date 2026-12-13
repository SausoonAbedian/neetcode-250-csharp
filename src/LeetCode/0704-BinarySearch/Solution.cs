// 704. Binary Search (Easy)
// https://leetcode.com/problems/binary-search/
// Run the tests: .\check.ps1 704
namespace LC0704_BinarySearch;

// O(log n) runtime.
public class Solution
{
    public int Search(int[] nums, int target)
    {
        var l = 0;
        var r = nums.Length - 1;

        while (l <= r)
        {
            var m = (l + r) / 2;

            if (nums[m] < target)
                l = m + 1;
            else if (nums[m] > target)
                r = m - 1;
            else
                return m;
        }

        return -1;
    }
}

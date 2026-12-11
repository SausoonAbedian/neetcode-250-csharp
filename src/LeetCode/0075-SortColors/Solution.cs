// 75. Sort Colors (Medium)
// https://leetcode.com/problems/sort-colors/
// Run the tests: .\check.ps1 75
namespace LC0075_SortColors;

// Sort in place without the library sort. Follow up: one pass, O(1) space.
public class Solution
{
    public void SortColors(int[] nums)
    {
        var items = new int[3];

        foreach (var item in nums)
            items[item]++;

        var p = 0;

        for (var i = 0; i < items.Length; i++)
        {
            for (var j = 0; j < items[i]; j++)
            {
                nums[p] = i;
                p++;
            }
        }
    }
}

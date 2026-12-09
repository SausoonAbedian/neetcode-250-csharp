// 70. Climbing Stairs (Easy)
// https://leetcode.com/problems/climbing-stairs/
// Run the tests: .\check.ps1 70
namespace LC0070_ClimbingStairs;

public class Solution
{
    public int ClimbStairs(int n)
    {
        if (n == 0) return 1;
        if (n < 0) return 0;

        return ClimbStairs(n - 1) + ClimbStairs(n - 2);
    }
}

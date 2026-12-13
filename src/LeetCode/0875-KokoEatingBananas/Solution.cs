// 875. Koko Eating Bananas (Medium)
// https://leetcode.com/problems/koko-eating-bananas/
// Run the tests: .\check.ps1 875
namespace LC0875_KokoEatingBananas;

public class Solution
{
    public int MinEatingSpeed(int[] piles, int h)
    {
        var low = 1;
        var high = piles.Max();

        while (low <= high)
        {
            var mid = low + (high - low) / 2;
            var hoursToFinish = HoursToFinish(piles, mid);

            if (hoursToFinish <= h)
                high = mid - 1;
            else
                low = mid + 1;
        }

        return low;
    }

    private static long HoursToFinish(int[] piles, int bananaPerHour)
    {
        long hoursToFinish = 0;

        foreach (var pile in piles)
        {
            hoursToFinish += pile / bananaPerHour;

            if (pile % bananaPerHour != 0)
                hoursToFinish += 1;
        }

        return hoursToFinish;
    }
}

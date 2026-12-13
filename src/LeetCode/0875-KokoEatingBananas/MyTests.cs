// Your own tests (e.g. cases LeetCode failed you on). tools/gen.ps1 never overwrites this file.
namespace LC0875_KokoEatingBananas;

public partial class SolutionTests
{
    // LeetCode submission: piles = [82,37], h = 6. Speeds 21..27 all take exactly 6 hours.
    [Fact] public void ExactHoursNotMinimum() => Assert.Equal(21, new Solution().MinEatingSpeed(new[] { 82, 37 }, 6));
}

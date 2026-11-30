// 682. Baseball Game (Easy)
// https://leetcode.com/problems/baseball-game/
// Run the tests: .\check.ps1 682
namespace LC0682_BaseballGame;

public class Solution
{
    public int CalPoints(string[] operations)
    {
        var sums = new List<int>();

        foreach (var curr in operations)
        {
            var idx = sums.Count - 1;

            switch (curr)
            {
                case "+":
                    sums.Add(sums[idx] + sums[idx - 1]);
                    break;
                case "D":
                    sums.Add(sums[idx] * 2);
                    break;
                case "C":
                    sums.RemoveAt(idx);
                    break;
                default:
                    sums.Add(Convert.ToInt32(curr));
                    break;
            };
        }

        return sums.Sum();
    }
}

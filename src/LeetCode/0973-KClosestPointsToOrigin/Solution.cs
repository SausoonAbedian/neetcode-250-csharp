// 973. K Closest Points to Origin (Medium)
// https://leetcode.com/problems/k-closest-points-to-origin/
// Run the tests: .\check.ps1 973
namespace LC0973_KClosestPointsToOrigin;

// Any order. The answer is guaranteed to be unique.
public class Solution
{
    public int[][] KClosest(int[][] points, int k)
    {
        var full = MergeSort(points, 0, points.Length - 1);
        var res = new int[k][];

        for (var i = 0; i < k; i++)
            res[i] = full[i];

        return res;
    }

    private static int[][] MergeSort(int[][] points, int s, int e)
    {
        if (e <= s)
            return points;

        var m = (s + e) / 2;

        MergeSort(points, s, m);
        MergeSort(points,m + 1, e);

        Merge(points, s, m, e);

        return points;
    }

    private static void Merge(int[][] points, int l, int m, int r)
    {
        var leftSize = m - l + 1;
        var rightSize = r - m;

        var leftArr = new int[leftSize][];
        var rightArr = new int[rightSize][];

        for (var i = 0; i < leftSize; i++)
            leftArr[i] = points[i + l];

        for (var i = 0; i < rightSize; i++)
            rightArr[i] = points[i + m + 1];

        var a = 0;
        var b = 0;
        var pos = l;

        while (a < leftSize && b < rightSize)
        {
            if (CalcDistance(rightArr[b]) < CalcDistance(leftArr[a]))
            {
                points[pos] = rightArr[b];
                b++;
            }
            else
            {
                points[pos] = leftArr[a];
                a++;
            }

            pos++;
        }

        while (a < leftSize)
        {
            points[pos] = leftArr[a];
            a++;
            pos++;
        }

        while (b < rightSize)
        {
            points[pos] = rightArr[b];
            b++;
            pos++;
        }
    }

    private static float CalcDistance(int[] point)
    {
        return System.MathF.Sqrt(point[0] * point[0] + point[1] * point[1]);
    }
}

// 74. Search a 2D Matrix (Medium)
// https://leetcode.com/problems/search-a-2d-matrix/
// Run the tests: .\check.ps1 74
namespace LC0074_SearchA2DMatrix;

// O(log(m * n)) runtime.
public class Solution
{
    public bool SearchMatrix(int[][] matrix, int target)
    {
        var lo = 0;
        var ro = matrix.Length - 1;

        while (lo <= ro)
        {
            var mo = (lo + ro) / 2;

            if (target > matrix[mo][matrix[mo].Length - 1])
                lo = mo + 1;
            else if (target < matrix[mo][0])
                ro = mo - 1;
            else
            {
                var li = 0;
                var ri = matrix[mo].Length - 1;

                while (li <= ri)
                {
                    var mi = (li + ri) / 2;

                    if (matrix[mo][mi] < target)
                        li = mi + 1;
                    else if (matrix[mo][mi] > target)
                        ri = mi - 1;
                    else
                        return true;
                }

                return false;
            }
        }

        return false;
    }
}

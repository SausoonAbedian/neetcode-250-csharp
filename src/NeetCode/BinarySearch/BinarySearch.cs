namespace BinarySearch;

public class Array
{
    public static int BinarySearch(int[] arr, int target)
    {
        var l = 0;
        var r = arr.Length - 1;

        while (l <= r)
        {
            var m = (l + r) / 2;

            if (arr[m] < target)
                l = m + 1;
            else if (arr[m] > target)
                r = m - 1;
            else
                return m;
        }

        return -1;
    }
}

namespace BinarySearchRange;

public class Range
{
    // Binary search on some range of values
    public static int BinarySearch(int low, int high)
    {
        while (low <= high)
        {
            var mid = (low + high) / 2;
            var res = IsCorrect(mid);

            if (res == -1)
                low = mid + 1;
            else if (res == 1)
                high = mid - 1;
            else
                return mid;
        }

        return -1;
    }

    // Return 1 if n is too big, -1 if too small, 0 if correct
    public static int IsCorrect(int n)
    {
        if (n > 10)
            return 1;
        else if (n < 10)
            return -1;
        else
            return 0;
    }
}

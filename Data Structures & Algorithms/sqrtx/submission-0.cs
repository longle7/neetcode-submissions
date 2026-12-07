public class Solution {
    public int MySqrt(int x) {
        int left = 1;
        int right = x;

        while (left <= right)
        {
            int mid = left + (right - left)/2;
            long midRes = (long)mid * mid;

            if (midRes == x) return mid;

            if (midRes > x) right = mid - 1;
            else left = mid + 1;
        }

        return right;
    }
}
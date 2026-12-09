public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int left = 1;
        int right = piles.Max();
        int res = right;

        while (left <= right)
        {
            int mid = left + (right - left)/2;

            long totalTime = 0;
            foreach (var p in piles)
            {
                totalTime += (int)Math.Ceiling((double)p / mid);
            }

            if (totalTime <= h)
            {
                res = mid;
                right = mid - 1;
            }
            else left = mid + 1;
        }

        return res;
    }
}

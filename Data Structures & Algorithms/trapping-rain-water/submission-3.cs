public class Solution {
    public int Trap(int[] height) {
        int left = 0;
        int right = height.Length - 1;
        int maxLeft = height[left];
        int maxRight = height[right];
        int res = 0;

        while (left < right)
        {
            if (maxLeft > maxRight)
            {
                right--;
                maxRight = Math.Max(maxRight, height[right]);
                res += maxRight - height[right];
            }
            else
            {
                left++;
                maxLeft = Math.Max(maxLeft, height[left]);
                res += maxLeft - height[left];
            }
        }
        return res;
    }
}

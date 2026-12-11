public class Solution {
    public int MajorityElement(int[] nums) {
        int candidate = nums[0];
        int count = 1;

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] == candidate) count++;
            else if (count == 1)
            {
                candidate = nums[i];
                count = 1;
            }
            else
            {
                count--;
            }
        }

        return candidate;
    }
}
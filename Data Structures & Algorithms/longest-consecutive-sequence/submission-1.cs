public class Solution {
    public int LongestConsecutive(int[] nums) {
        var myMap = new HashSet<int>(nums);
        int res = 0;

        foreach (var n in myMap)
        {
            if (!myMap.Contains(n - 1))
            {
                int length = 1;
                while (myMap.Contains(n + length)) length++;
                res = Math.Max(res, length);
            }
        }

        return res;
    }
}

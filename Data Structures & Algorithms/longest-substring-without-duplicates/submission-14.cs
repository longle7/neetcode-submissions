public class Solution {
    public int LengthOfLongestSubstring(string s) {
        var map = new HashSet<char>();
        int left = 0;
        int res = 0;

        for (int right = 0; right < s.Length; right++)
        {
            while (map.Contains(s[right])) map.Remove(s[left++]);

            map.Add(s[right]);
            res = Math.Max(res, map.Count());
        }
        return res;
    }
}

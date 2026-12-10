public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        for (int i = 0; i < strs[0].Length; i++)
        {
            foreach (var s in strs)
            {
                if (i >= s.Length || strs[0][i] != s[i]) return strs[0][..i];
            }
        }

        return strs[0];
    }
}
public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;

        var alpha = new int[26];

        foreach (var c in s)
        {
            alpha[c - 'a']++;
        }

        foreach (var c in t)
        {
            if (alpha[c - 'a'] == 0) return false;
            else alpha[c - 'a']--;
        }

        return true;

        
    }
}

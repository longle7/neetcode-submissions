public class Solution {
    public bool IsValid(string s) {
        var myStack = new Stack<char>();
        var myDict = new Dictionary<char, char>()
        {
            [']'] = '[',
            [')'] = '(',
            ['}'] = '{'
        };

        foreach (var c in s)
        {
           if (c == ']' || c == ')' || c == '}')
            {
                if (myStack.Count == 0 || myStack.Pop() != myDict[c]) return false;
                continue;
            }
            myStack.Push(c);
        }

        return myStack.Count() == 0;
    }
}

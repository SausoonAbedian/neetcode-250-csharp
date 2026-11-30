// 20. Valid Parentheses (Easy)
// https://leetcode.com/problems/valid-parentheses/
// Run the tests: .\check.ps1 20
namespace LC0020_ValidParentheses;

public class Solution
{
    public bool IsValid(string s)
    {
        if (s.Length % 2 != 0) return false;

        var stack = new Stack<char>();

        var pairs = new Dictionary<char, char>
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };

        foreach (var c in s)
        {
            if (pairs.TryGetValue(c, out var pair))
            {
                if (stack.Count == 0)
                    return false;

                if (pair == stack.Peek())
                    stack.Pop();
                else
                    return false;
            }
            else
            {
                stack.Push(c);
            }
        }

        return stack.Count == 0;
    }
}

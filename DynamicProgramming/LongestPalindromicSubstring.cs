using Common;
using Problems.Common;
using System.Text;

namespace DynamicProgramming;

internal class LongestPalindromicSubstringSolution : ISolution<string, string>
{

    public List<Func<string, string>> ObsoleteSolutions => new List<Func<string, string>>
    {
        LongestPalindromeFirstTry
    };

    public string Solve(string s)
    {
        return LongestPalindromeFirstTry(s);
    }
    public string LongestPalindromeManacherAlgo(string s)
    {
        return s;
    }

    private string PreProcess(string s)
    {
        if (s.Length == 0) return "^$";
        var sb = new StringBuilder("^");

        foreach (var c in s)
        {
            sb.Append("#").Append(c);
        }
        sb.Append("$");
        return sb.ToString();
    }
    public string LongestPalindromeFirstTry(string s)
    {
        if (s.Length <= 2)
        {
            return s.FirstOrDefault().ToString();
        }
        int start = 0;
        int maxLength = 0;
        for (var i = 0; i < s.Length; i++)
        {
            var newMax = CalcMax(s, i);
            if (newMax > maxLength)
            {
                maxLength = newMax;
                start = i - (maxLength - 1) / 2;
            }
        }
        return s.Substring(start, maxLength);
    }
    private int CalcMax(string s, int center)
    {
        var left1 = center;
        var left2 = center;
        var right1 = center + 1;
        var right2 = center;
        while (left1 >= 0 && right1 < s.Length && s[left1] == s[right1])
        {
            left1--;
            right1++;
        }
        while (left2 >= 0 && right2 < s.Length && s[left2] == s[right2])
        {
            left2--;
            right2++;
        }
        var max1 = right1 - left1 - 1;
        var max2 = right2 - left2 - 1;
        return max1 > max2 ? max1 : max2;

    }

}

public class LongestPalindromicSubstringProblem : Problem<string, string>
{
    public override IEnumerable<TestCase<string, string>> TestCases => new List<TestCase<string, string>>
    {
        // 1. Standard cases with odd and even length palindromes
        new TestCase<string, string> { Input = "babad", Expected = "bab" },
        new TestCase<string, string> { Input = "cbbd", Expected = "bb" },

        // 2. Edge case: Single character
        new TestCase<string, string> { Input = "a", Expected = "a" },

        // 3. Edge case: Empty string
        new TestCase<string, string> { Input = "", Expected = "" },

        // 4. All characters are the same
        new TestCase<string, string> { Input = "aaaa", Expected = "aaaa" },

        // 5. No palindrome longer than 1 character
        new TestCase<string, string> { Input = "abcdef", Expected = "a" }, // Any single character is valid

        // 6. The entire string is a palindrome
        new TestCase<string, string> { Input = "racecar", Expected = "racecar" },

        // 7. Palindrome located at the very beginning
        new TestCase<string, string> { Input = "anabacd", Expected = "aba" },

        // 8. Palindrome located at the very end
        new TestCase<string, string> { Input = "abcdaba", Expected = "aba" },

        // 9. Long string with multiple distinct palindromes
        new TestCase<string, string> { Input = "forgeeksskeegfor", Expected = "geeksskeeg" }
    };
    public override ISolution<string, string> Solution => new LongestPalindromicSubstringSolution();
}


namespace CSharpPracticum.Common;

public static class StringExtensions
{
    public static bool IsPalindrome(this string s)
    {
        if (string.IsNullOrEmpty(s)) return true;
        int left = 0, right = s.Length - 1;
        while (left < right)
        {
            while (left < right && !char.IsLetterOrDigit(s[left])) left++;
            while (left < right && !char.IsLetterOrDigit(s[right])) right--;
            if (char.ToLower(s[left]) != char.ToLower(s[right])) return false;
            left++;
            right--;
        }
        return true;
    }

    public static int WordCount(this string s)
    {
        if (string.IsNullOrEmpty(s)) return 0;
        int count = 0;
        bool inWord = false;
        foreach (char c in s)
        {
            if (char.IsLetterOrDigit(c))
            {
                if (!inWord)
                {
                    count++;
                    inWord = true;
                }
            }
            else inWord = false;
        }
        return count;
    }

    public static string ReverseString(this string s)
    {
        if (string.IsNullOrEmpty(s) || s.Length == 1) return s ?? string.Empty;
        char[] chars = s.ToCharArray();
        for (int i = 0; i < chars.Length / 2; i++)
        {
            (chars[i], chars[chars.Length - 1 - i]) = (chars[chars.Length - 1 - i], chars[i]);
        }
        return new string(chars);
    }
}
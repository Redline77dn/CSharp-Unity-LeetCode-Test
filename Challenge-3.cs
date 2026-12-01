// Question 3: Valid Anagram
// Difficulty: Easy

// Given two strings `s` and `t`, return true if `t` is an anagram of `s`, and false otherwise.

// An anagram is a word formed by rearranging the letters of another word.

// Example 1:
// Input:  s = "anagram", t = "nagaram"
// Output: true

// Example 2:
// Input:  s = "rat", t = "car"
// Output: false

// Implement:
public bool IsAnagram(string s, string t)
{
    if (s.Length != t.Length)
    {
        return false;
    }

    var charCount = new Dictionary<char, int>();

    foreach (var c in s)
    {
        if (charCount.ContainsKey(c))
        {
            charCount[c]++;
        }
        else
        {
            charCount[c] = 1;
        }
    }

    foreach (var c in t)
    {
        if (!charCount.ContainsKey(c))
        {
            return false;
        }

        charCount[c]--;

        if (charCount[c] < 0)
        {
            return false;
        }
    }

    return true;
}

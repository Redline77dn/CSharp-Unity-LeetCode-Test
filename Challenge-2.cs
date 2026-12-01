// Question 2: Contains Duplicate
// Difficulty: Easy

// Given an integer array `nums`, return true if any value appears at least twice. Return false if every element is unique.

// Example 1:
// Input:  [1, 2, 3, 1]
// Output: true

// Example 2:
// Input:  [1, 2, 3, 4]
// Output: false

// Example 3:
// Input:  [1, 1, 1, 3, 3, 4, 3, 2, 4, 2]
// Output: true

private List<int> uniqueElements;

// Implement:
public bool ContainsDuplicate(int[] nums)
{
    uniqueElements = new();
    foreach(var entry in nums)
    {
        if (uniqueElements.Contains(entry))
        {
            return true;
        }
        else
        {
            uniqueElements.Add(entry);
            return false;
        }
    }
}

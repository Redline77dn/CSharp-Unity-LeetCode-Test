// Question 1: Move Zeroes
// Difficulty: Easy

// Given an integer array `nums`, move all zeroes to the end of the array while maintaining the relative order of non-zero elements.

// You must modify the original array without making a copy.

// Example 1:
// Input:  [0, 1, 0, 3, 12]
// Output: [1, 3, 12, 0, 0]

// Example 2:
// Input:  [0]
// Output: [0]

// Implement:
public void MoveZeroes(int[] nums)
{
    for (int i = 0; i < nums.Length; i++)
    {
        if (nums[i] <= 0)
        {
            nums[nums.length - 1] = nums[i];
        }
    }
}

// Constraints:
// - 1 <= nums.Length <= 10000
// - Try to achieve O(n) time complexity.
// - Use O(1) extra space.

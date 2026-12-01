// Question 4: Maximum Subarray
// Difficulty: Medium

// Given an integer array `nums`, find the contiguous subarray with the largest sum and return its sum.

// Example 1:
// Input:  [-2, 1, -3, 4, -1, 2, 1, -5, 4]
// Output: 6

// Explanation: [4, -1, 2, 1] has the largest sum.

// Example 2:
// Input:  [1]
// Output: 1

// Example 3:
// Input:  [5, 4, -1, 7, 8]
// Output: 23

// Implement:
public int MaxSubArray(int[] nums)
{
    int maxSum = nums[0];
    int currentSum = nums[0];

    for (int i = 1; i < nums.Length; i++)
    {
        currentSum = Math.Max(nums[i], currentSum + nums[i]);
        maxSum = Math.Max(maxSum, currentSum);
    }

    return maxSum;
}

// Question 5: Best Time to Buy and Sell Stock
// Difficulty: Easy

// You are given an array `prices` where `prices[i]` is the price of a stock on day `i`.

// You want to maximize your profit by choosing one day to buy and a different day in the future to sell.

// Return the maximum profit. If no profit is possible, return 0.

// Example 1:
// Input:  [7, 1, 5, 3, 6, 4]
// Output: 5

// Explanation: Buy at 1 and sell at 6.

// Example 2:
// Input:  [7, 6, 4, 3, 1]
// Output: 0

// Implement:
public int MaxProfit(int[] prices)
{
    int minPrice = int.MaxValue;
    int maxProfit = 0;

    foreach (var price in prices)
    {
        if (price < minPrice)
        {
            minPrice = price;
        }
        else if (price - minPrice > maxProfit)
        {
            maxProfit = price - minPrice;
        }
    }

    return maxProfit;
}

/*
LeetCode #121: Best Time to Buy and Sell Stock

    public class Solution {
        public int MaxProfit(int[] prices) {
        
        }
    }
*/

/*
You are given an array prices where prices[i] is the price of a given stock on the ith day.
You want to maximize your profit by choosing a single day to buy one stock and choosing a different day in the future to sell that stock.

Return the maximum profit you can achieve from this transaction. If you cannot achieve any profit, return 0.

Example 1:
    Input: prices = [7,1,5,3,6,4]
    Output: 5
    Explanation: Buy on day 2 (price = 1) and sell on day 5 (price = 6), profit = 6-1 = 5.
        Note that buying on day 2 and selling on day 1 is not allowed because you must buy before you sell.

Example 2:
    Input: prices = [7,6,4,3,1]
    Output: 0
    Explanation: In this case, no transactions are done and the max profit = 0.
*/

namespace Assignment_11._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] prices = [7, 1, 5, 3, 6, 4];
            Console.WriteLine($"Input: prices = [{String.Join(',',prices)}]");
            Console.WriteLine($"Output: {MaxProfit(prices)}\n");

            prices = [7, 6, 4, 3, 1];
            Console.WriteLine($"Input: prices = [{String.Join(',', prices)}]");
            Console.WriteLine($"Output: {MaxProfit(prices)}\n");
        }

        public static int MaxProfit(int[] prices)
        {
            #region Second Attempt
            int buyDay = 0;
            int sellDay = 1;
            int profit = 0;

            while (sellDay < prices.Length)
            {
                if (prices[buyDay] < prices[sellDay])
                {
                    profit = Math.Max(profit, prices[sellDay] - prices[buyDay]);
                }
                else // if price on buyDay > price on sellDay
                    buyDay = sellDay;

                sellDay++;
            }

            return profit;
            #endregion

            #region First Attempt
            profit = 0;

            for (int buy = 0; buy < prices.Length; buy++)
            {
                for (int sell = buy+1; sell < prices.Length; sell++)
                {
                    profit = Math.Max(profit, prices[sell] - prices[buy]);
                }
            }
            #endregion

            return profit;
        }
    }
}

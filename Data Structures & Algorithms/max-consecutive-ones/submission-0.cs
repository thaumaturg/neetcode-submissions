public class Solution
{
    public int FindMaxConsecutiveOnes(int[] nums)
    {
        int[] results = new int[nums.Length];
        int streak = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 1)
            {
                streak++;
            }
            
            if (nums[i] == 0 || i == nums.Length-1)
            {
                results[i] = streak;
                streak = 0;
            }
        }

        Array.Sort(results);
        return results[^1];
    }
}

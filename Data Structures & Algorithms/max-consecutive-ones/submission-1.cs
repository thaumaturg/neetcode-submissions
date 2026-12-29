public class Solution
{
    public int FindMaxConsecutiveOnes(int[] nums)
    {
        int allTimeMax = 0;
        int streak = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 1)
            {
                streak++;
            }
            
            if (nums[i] == 0 || i == nums.Length - 1)
            {
                allTimeMax = streak > allTimeMax ? streak : allTimeMax;
                streak = 0;
            }
        }

        return allTimeMax;
    }
}

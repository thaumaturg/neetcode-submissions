public class Solution {
    public bool hasDuplicate(int[] nums) {
        // Part of Arrays And Hashing

        // #1 - Brute-force solution:
        // Pick every number in nums and compare it to every other number
        // "Time Limit Exceeded"
        // Time O(n^2) 
        // Space O(1)
        /*
        for (int i = 0; i < nums.Length; i++)
        {
            int count = 0;
            for (int j = 0; j < nums.Length; j++)
            {
                if (nums[i] == nums[j])
                    count++;
                if (count >= 2)
                    return true;
            }
        }
        return false;
        */

        // #2 - Sorting solution:
        // Any duplicates in the array will be adjacent
        // Only have to interate through the array once
        // Time: 1 iteration - O(n), but + sorting O(n*log(n))
        // Space: O(1)
        /*
        Array.Sort(nums);
        for (int i = 0; i < nums.Length - 1; i++){
            if (nums[i] == nums[i+1])
                return true;
        }
        return false;
        */

        // #3 - HashSet solution:
        // Sacrifice space for better time
        // HashSet will allow: insert O(1), check if contains
        // Time: O(n) - go through array once
        // Space: O(n) - HashSet will use memory up to the size of input array (n)
        HashSet<int> xxx = new HashSet<int>();
        for (int i = 0; i < nums.Length; i++){
            if (xxx.Contains(nums[i]))
                return true;
            xxx.Add(nums[i]);
        }
        return false;
    }
}
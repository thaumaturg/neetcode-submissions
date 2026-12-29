public class Solution
{
    public int[] ReplaceElements(int[] arr)
    {
        int rightMax = -1;

        for (int i = arr.Length - 1; i > -1 ; i--)
        {
            int newMax = arr[i] > rightMax ? arr[i] : rightMax;
            arr[i] = rightMax;
            rightMax = newMax;
        }

        return arr;
    }
}

public class Solution
{
    public int[] ReplaceElements(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            arr[i] = -1;

            for (int j = i + 1; j < arr.Length; j++)
            {
                arr[i] = arr[j] > arr[i] ? arr[j] : arr[i];
            }
        }

        arr[^1] = -1;

        return arr;
    }
}

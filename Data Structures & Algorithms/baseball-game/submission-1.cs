using System.Collections.Generic;

public class Solution
{
    public int CalPoints(string[] operations)
    {
        List<int> scores = new List<int>();
        int result = 0;
    
        foreach (string operation in operations)
        {
            int value = 0;
            switch(operation)
            {
                case "+":
                    value = scores[^1] + scores[^2];
                    scores.Add(value);
                    break;
                case "D":
                    value = scores[^1] *2;
                    scores.Add(value);
                    break;
                case "C":
                    value = scores[^1] * (-1);
                    scores.RemoveAt(scores.Count()-1);
                    break;
                default:
                    value = int.Parse(operation);
                    scores.Add(value);
                    break;
            }

            result += value;
        }

        return result;
    }
}
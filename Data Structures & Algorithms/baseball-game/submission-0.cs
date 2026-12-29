using System.Collections.Generic;

public class Solution
{
    public int CalPoints(string[] operations)
    {
        List<int> scores = new List<int>();
    

        foreach (string operation in operations)
        {
            switch(operation)
            {
                case "+":
                    scores.Add(scores[^1] + scores[^2]);
                    break;
                case "D":
                    scores.Add(scores[^1] *2);
                    break;
                case "C":
                    scores.RemoveAt(scores.Count()-1);
                    break;
                default:
                    scores.Add(int.Parse(operation));
                    break;
            }
        }

        int result = 0;
        foreach (int score in scores)
        {
            result += score;
        }

        return result;
    }
}
public class Solution
{
    public bool IsValid(string s)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char c in s)
        {
            switch (c)
            {
                case '{':
                case '[':
                case '(':
                    stack.Push(c);
                    break;
                case '}':
                    if (stack.Count != 0 && stack.Peek() == '{')
                    {
                        stack.Pop();
                        break;
                    }
                    else
                    {
                        return false;
                    }
                case ']':
                    if (stack.Count != 0 && stack.Peek() == '[')
                    {
                        stack.Pop();
                        break;
                    }
                    else
                    {
                        return false;
                    }
                case ')':
                    if (stack.Count != 0 && stack.Peek() == '(')
                    {
                        stack.Pop();
                        break;
                    }
                    else
                    {
                        return false;
                    }
                default:
                    return false;
            }
        }

        return stack.Count == 0 ? true : false;
    }
}

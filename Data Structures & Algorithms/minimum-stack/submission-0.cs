public class MinStack
{
    private readonly List<int> stack;
    private readonly List<int> minimums;

    public MinStack()
    {
        stack = new List<int>();
        minimums = new List<int>();
    }
    
    public void Push(int val)
    {
        stack.Add(val);

        if (minimums.Count() == 0)
        {
            minimums.Add(val);
        }
        else
        {
            minimums.Add(minimums[^1] < val ? minimums[^1] : val);
        }
    }
    
    public void Pop()
    {
        stack.RemoveAt(stack.Count()-1);
        minimums.RemoveAt(minimums.Count()-1);
    }
    
    public int Top()
    {
        return stack[^1];
    }
    
    public int GetMin()
    {
        return minimums[^1];
    }
}

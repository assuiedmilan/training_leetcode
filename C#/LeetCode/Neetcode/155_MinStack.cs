using System.Collections.Generic;

namespace LeetCode.Neetcode;

/* https://leetcode.com/problems/min-stack/description/ */
public class MinStack
{
    Stack<int> m_Stack = new();
    Stack<int[]> m_MinimumStack = new();

    int m_CurrentMin;
    int m_CurrentMinCount;

    public void Push(int val)
    {
    }

    public void Pop()
    {
    }
    
    public int Top()
    {
        return 0;
    }
    
    public int GetMin()
    {
        return 0;
    }
}

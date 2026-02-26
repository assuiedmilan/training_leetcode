namespace LeetCode.Others;

/* https://leetcode.com/problems/minimize-xor/ */
public class MinimizeXor
{
    bool[] m_FlippedBitsTracker;
    int m_RemainingBitsToFlip;
    
    public int Solution(int num1, int num2)
    {
        return 0;
    }
    
    static int CountSetBits(int bitmask)
    {
        var count = 0;

        while (bitmask != 0)
        {
            count += bitmask & 1;
            bitmask >>= 1;
        }

        return count;
    }
    
    int FlipBit(int bitmask, int i, bool flipIfSet)
    {
        var isBitSet = (bitmask & (1 << i)) != 0;

        if (isBitSet == flipIfSet)
        {
            bitmask ^= 1 << i;
            m_FlippedBitsTracker[i] = true;
            m_RemainingBitsToFlip--;
        }

        return bitmask;
    }
}

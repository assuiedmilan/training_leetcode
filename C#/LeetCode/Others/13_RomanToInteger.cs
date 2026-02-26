using System;
using System.Collections.Generic;

namespace LeetCode.Others;

/* https://leetcode.com/problems/roman-to-integer/description/ */
public class RomanToInteger
{   
    static readonly Dictionary<string, int> k_ValuesMap = new()
    {
        { "I", 1 },
        { "IV", 4 },
        { "V", 5 },
        { "IX", 9 },
        { "X", 10 },
        { "XL", 40 },
        { "L", 50 },
        { "XC", 90 },
        { "C", 100 },
        { "CD", 400 },
        { "D", 500 },
        { "CM", 900 },
        { "M", 1000 }
    };
    
    public int Solution(string s)
    {
        return 0;
    }
}
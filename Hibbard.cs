using System.Collections.Generic;

namespace ShellSortLab.Gaps.Team;

public static class Hibbard
{
    public static List<long> Generate(int n)
    {
        var gaps = new List<long>();
        int k = 1;
        while (true)
        {
            long h = (long)Math.Pow(2, k) - 1;
            if (h >= n) break;
            gaps.Add(h);
            k++;
        }
        gaps.Reverse();
        return gaps;
    }
}
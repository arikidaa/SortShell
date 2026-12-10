using System.Collections.Generic;

namespace ShellSortLab.Gaps.Team;

public static class Lee2021
{
    public static List<long> Generate(int n)
    {
        var gaps = new List<long>();
        double y = 2.243609061420001;
        int k = 1;
        while (true)
        {
            long h = (long)Math.Ceiling((Math.Pow(y, k) - 1) / (y - 1));
            if (h >= n) break;
            gaps.Add(h);
            k++;
        }
        gaps.Reverse();
        return gaps;
    }
}
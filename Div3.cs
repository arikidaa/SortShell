namespace ShellSortLab.Gaps;

public static class Div3
{
    public static List<long> Generate(int n)
    {
        var gaps = new List<long>();
        int h = n / 3;

        while (h >= 1)
        {
            gaps.Add(h);
            h = h / 3;
        }

        if (gaps.Count == 0 || gaps[gaps.Count - 1] != 1)
        {
            gaps.Add(1);
        }

        return gaps;
    }
}
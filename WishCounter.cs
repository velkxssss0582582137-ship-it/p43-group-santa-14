static class WishCounter
{
    // Условие: README.md, пункт 4.
    public static Dictionary<string, int> CountWishes(List<string> wishes)
    {
        var counts = new Dictionary<string, int>();
        foreach (string wish in wishes)
        {
            if (counts.ContainsKey(wish))
                counts[wish]++;
            else
                counts[wish] = 1;
        }
        return counts;
    }
}

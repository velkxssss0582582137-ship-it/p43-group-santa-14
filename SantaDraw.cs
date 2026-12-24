static class SantaDraw
{
    // Условие: README.md, пункт 1.
    public static Dictionary<string, string> MakeDraw(List<string> names)
    {
        var draw = new Dictionary<string, string>();
        for (int i = 0; i < names.Count; i++)
        {
            string next = names[(i + 1) % names.Count];
            draw[names[i]] = next;
        }
        return draw;
    }

    // Условие: README.md, пункт 2.
    public static bool IsFair(Dictionary<string, string> draw)
    {
        var recipients = new HashSet<string>();
        foreach (var pair in draw)
        {
            if (pair.Key == pair.Value)
                return false;
            if (!draw.ContainsKey(pair.Value))
                return false;
            if (!recipients.Add(pair.Value))
                return false;
        }
        return true;
    }
}

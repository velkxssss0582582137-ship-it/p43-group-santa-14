static class GiftChain
{
    // Условие: README.md, пункт 3.
    public static List<string> Chain(Dictionary<string, string> draw, string start)
    {
        var chain = new List<string>();
        string current = start;
        do
        {
            chain.Add(current);
            current = draw[current];
        }
        while (current != start);
        return chain;
    }
}

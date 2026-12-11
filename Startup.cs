using System;
using System.Collections.Generic;
using System.Linq;

namespace destiny2tool2026;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "wmac-5761bd";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// bsxq-1c01
